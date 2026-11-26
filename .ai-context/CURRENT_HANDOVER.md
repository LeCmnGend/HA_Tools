# Current AI handover
NOW: HA EQL source is in HA_EQL (clean port) with its 241 Assets in Resources/HA_EQL/Assets. The app builds (net48 Release, 0 errors, 0 warnings) and the deployed copy at C:\HA_TOOL\HA EQL launches and responds. It is open on the desktop for the user's manual test.
DECISIONS: User authorised build, test, fix, deploy to C, open for testing, then commit and push. Deploy target C:\HA_TOOL\HA EQL is the existing folder of this app; overwrite-copy per the standing protocol rule.
LIMIT: No unit-test project exists; the test was a build plus launch smoke test. MDB/ETABS import and the calculation path were not exercised by an automated run. Not verified: end-to-end import and calculation results.
NEXT: User tests HA EQL on C and reports issues; fix any found, then rebuild and redeploy.
