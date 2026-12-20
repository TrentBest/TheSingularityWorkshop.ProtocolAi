import sys, unittest
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from verify_fsm_api_adoption import GateError, latest_matching_run, validate_jobs, validate_run
SHA="a"*40
BUILD={"file":"build.yml","workflow_id":369368165,"required_jobs":{"build-and-test","Verify live Sith compliance"},"non_validation_jobs":{"publish_nuget":"skipped"}}
SITH={"file":"sith-policy.yml","workflow_id":407704191,"required_jobs":{"Evaluate permanent branch policy"},"non_validation_jobs":{}}
RUN={"id":10,"workflow_id":369368165,"head_sha":SHA,"head_branch":"development","event":"push","path":".github/workflows/build.yml@refs/heads/development","status":"completed","conclusion":"success","run_attempt":1,"created_at":"2026-12-20T00:00:00Z","run_number":100}
JOBS=[{"name":"build-and-test","status":"completed","conclusion":"success"},{"name":"Verify live Sith compliance","status":"completed","conclusion":"success"},{"name":"publish_nuget","status":"completed","conclusion":"skipped"}]
class AdoptionEvidenceTests(unittest.TestCase):
 def blocked(self,run=None,jobs=None,workflow=BUILD):
  with self.assertRaises(GateError):
   validate_run(run,sha=SHA,workflow=workflow) if run is not None else validate_jobs(jobs,workflow)
 def test_exact_development_push_passes(self):
  validate_run(RUN,sha=SHA,workflow=BUILD); validate_jobs(JOBS,BUILD)
 def test_wrong_head_branch_event_workflow_or_conclusion_blocks(self):
  for key,value in (("head_sha","b"*40),("head_branch","master"),("event","workflow_dispatch"),("workflow_id",999),("path",".github/workflows/other.yml"),("status","in_progress"),("conclusion","failure")):
   self.blocked(run=dict(RUN,**{key:value}))
 def test_missing_pending_or_failed_required_job_blocks(self):
  self.blocked(jobs=JOBS[:-1])
  self.blocked(jobs=[dict(JOBS[0],conclusion="failure"),JOBS[1],JOBS[2]])
  self.blocked(jobs=[dict(JOBS[0],status="in_progress",conclusion=None),JOBS[1],JOBS[2]])
 def test_nuget_publish_must_remain_skipped(self):
  self.blocked(jobs=[JOBS[0],JOBS[1],dict(JOBS[2],conclusion="success")])
  self.blocked(jobs=[JOBS[0],JOBS[1],dict(JOBS[2],status="in_progress",conclusion=None)])
 def test_unexpected_or_duplicate_jobs_fail_closed(self):
  self.blocked(jobs=JOBS+[{"name":"new-gate","status":"completed","conclusion":"success"}])
  self.blocked(jobs=JOBS+[dict(JOBS[0])])
 def test_sith_policy_requires_its_exact_successful_job(self):
  run=dict(RUN,workflow_id=SITH["workflow_id"],path=".github/workflows/sith-policy.yml@refs/heads/development")
  validate_run(run,sha=SHA,workflow=SITH)
  validate_jobs([{"name":"Evaluate permanent branch policy","status":"completed","conclusion":"success"}],SITH)
  self.blocked(jobs=[{"name":"Evaluate permanent branch policy","status":"completed","conclusion":"failure"}],workflow=SITH)
 def test_latest_matching_run_ignores_other_heads_and_uses_latest_attempt(self):
  old=dict(RUN,id=11,run_attempt=1); new=dict(RUN,id=12,run_attempt=2); stale=dict(RUN,id=13,head_sha="c"*40,run_attempt=9)
  found=latest_matching_run({"workflow_runs":[old,stale,new]},sha=SHA,workflow=BUILD)
  self.assertEqual(found["id"],12)
  self.assertIsNone(latest_matching_run({"workflow_runs":[stale]},sha=SHA,workflow=BUILD))
if __name__=="__main__": unittest.main()
