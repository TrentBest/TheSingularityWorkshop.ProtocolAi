#!/usr/bin/env python3
"""Fail-closed, exact-commit FSM_API playground-adoption evidence gate."""
from __future__ import annotations
import argparse, json, subprocess, sys, time
from datetime import datetime, timezone

REPOSITORY = "TrentBest/TheSingularityWorkshop.ProtocolAi"
DEVELOPMENT = "development"
WORKFLOWS = (
    {"file":"build.yml","workflow_id":369368165,
     "required_jobs":{"build-and-test","Verify live Sith compliance"},
     "non_validation_jobs":{"publish_nuget":"skipped"}},
    {"file":"sith-policy.yml","workflow_id":407704191,
     "required_jobs":{"Evaluate permanent branch policy"},"non_validation_jobs":{}},
)

class GateError(RuntimeError):
    pass

def validate_run(run, *, sha, workflow):
    if not isinstance(run,dict): raise GateError("workflow run is not an object")
    if run.get("workflow_id") != workflow["workflow_id"]: raise GateError(f"{workflow['file']}: unexpected workflow identity")
    if run.get("head_sha") != sha: raise GateError(f"{workflow['file']}: run does not match exact source SHA")
    if run.get("head_branch") != DEVELOPMENT or run.get("event") != "push": raise GateError(f"{workflow['file']}: evidence is not from a development push")
    path=run.get("path")
    if not isinstance(path,str) or path.split("@",1)[0] != f".github/workflows/{workflow['file']}": raise GateError(f"{workflow['file']}: unexpected workflow definition path")
    if run.get("status") != "completed": raise GateError(f"{workflow['file']}: workflow is not complete")
    if run.get("conclusion") != "success": raise GateError(f"{workflow['file']}: workflow conclusion is {run.get('conclusion')!r}")

def validate_jobs(jobs, workflow):
    if not isinstance(jobs,list): raise GateError(f"{workflow['file']}: jobs response is not an array")
    by_name={}
    for job in jobs:
        if not isinstance(job,dict) or not isinstance(job.get("name"),str): raise GateError(f"{workflow['file']}: malformed job evidence")
        name=job["name"]
        if name in by_name: raise GateError(f"{workflow['file']}: duplicate job {name!r}")
        by_name[name]=job
    required=workflow["required_jobs"]; optional=workflow["non_validation_jobs"]
    if set(by_name) != required | set(optional):
        missing=sorted((required | set(optional))-set(by_name)); unexpected=sorted(set(by_name)-required-set(optional))
        raise GateError(f"{workflow['file']}: job inventory mismatch; missing={missing}, unexpected={unexpected}")
    for name in required:
        job=by_name[name]
        if job.get("status")!="completed" or job.get("conclusion")!="success": raise GateError(f"{workflow['file']}: required job {name!r} did not pass")
    for name, conclusion in optional.items():
        job=by_name[name]
        if job.get("status")!="completed" or job.get("conclusion")!=conclusion: raise GateError(f"{workflow['file']}: non-validation job {name!r} must remain {conclusion}")

def latest_matching_run(payload, *, sha, workflow):
    runs=payload.get("workflow_runs") if isinstance(payload,dict) else None
    if not isinstance(runs,list): raise GateError(f"{workflow['file']}: GitHub returned no workflow_runs array")
    matches=[r for r in runs if isinstance(r,dict) and r.get("workflow_id")==workflow["workflow_id"]
      and r.get("head_sha")==sha and r.get("head_branch")==DEVELOPMENT and r.get("event")=="push"
      and isinstance(r.get("path"),str) and r["path"].split("@",1)[0]==f".github/workflows/{workflow['file']}"]
    if not matches: return None
    return max(matches,key=lambda r:(int(r.get("run_attempt",1)),r.get("created_at",""),int(r.get("run_number",0))))

def gh_json(*args):
    result=subprocess.run(["gh","api",*args],check=True,text=True,capture_output=True)
    try: value=json.loads(result.stdout)
    except json.JSONDecodeError as exc: raise GateError("GitHub API returned malformed JSON") from exc
    if not isinstance(value,dict): raise GateError("GitHub API returned an unexpected response shape")
    return value

def verify_exact_head(sha, timeout_seconds=3600, poll_seconds=20):
    if len(sha)!=40 or any(c not in "0123456789abcdef" for c in sha): raise GateError("source SHA must be a full 40-character lowercase commit hash")
    deadline=time.monotonic()+timeout_seconds; selected={}
    while True:
        pending=[]
        for workflow in WORKFLOWS:
            payload=gh_json(f"repos/{REPOSITORY}/actions/workflows/{workflow['file']}/runs?branch={DEVELOPMENT}&head_sha={sha}&event=push&per_page=100")
            run=latest_matching_run(payload,sha=sha,workflow=workflow)
            if run is None or run.get("status")!="completed":
                pending.append(workflow["file"]); continue
            validate_run(run,sha=sha,workflow=workflow)
            jobs=gh_json(f"repos/{REPOSITORY}/actions/runs/{run['id']}/jobs?per_page=100")
            validate_jobs(jobs.get("jobs"),workflow)
            selected[workflow["file"]]={"run_id":run["id"],"run_attempt":run.get("run_attempt",1),"html_url":run.get("html_url")}
        if not pending:
            return {"status":"FULL_PASS","repository":REPOSITORY,"branch":DEVELOPMENT,"source_sha":sha,
              "validation_runs":selected,"evaluated_at_utc":datetime.now(timezone.utc).isoformat(),
              "publication":"excluded; NuGet publish job must remain skipped","pages":"excluded"}
        if time.monotonic()>=deadline: raise GateError("timed out waiting for exact-head validation workflows: "+", ".join(pending))
        time.sleep(poll_seconds)

def main():
    parser=argparse.ArgumentParser(); parser.add_argument("--sha",required=True)
    parser.add_argument("--timeout-seconds",type=int,default=3600); parser.add_argument("--poll-seconds",type=int,default=20)
    args=parser.parse_args()
    try: print(json.dumps(verify_exact_head(args.sha,args.timeout_seconds,args.poll_seconds),sort_keys=True)); return 0
    except (GateError,subprocess.CalledProcessError) as exc:
        print(json.dumps({"status":"BLOCKED","reason":str(exc)},sort_keys=True),file=sys.stderr); return 1
if __name__=="__main__": raise SystemExit(main())
