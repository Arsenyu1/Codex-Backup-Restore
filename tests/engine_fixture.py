import json, os, pathlib, sqlite3, zipfile, re, base64, io, shutil, subprocess, hashlib
root = pathlib.Path(os.environ["RUNNER_TEMP"]) / "codex-fixture-121"
if root.exists(): shutil.rmtree(root)
root.mkdir()
source = root / "source-profile"
project = root / "sample-workspace"
source.mkdir(); project.mkdir()
(project / "sample.txt").write_text("synthetic project only",encoding="utf-8")
thread = "10000000-0000-4000-8000-000000000001"
local_id, server_id = "fixture-local", "fixture-server"
sessions = source / "sessions"
sessions.mkdir()
rollout = sessions / ("rollout-" + thread + ".jsonl")
rollout.write_text('{"type":"message","text":"synthetic chat"}\n',encoding="utf-8")
db = sqlite3.connect(source / "state_1.sqlite")
db.executescript("""
CREATE TABLE projects(id TEXT PRIMARY KEY, name TEXT, metadata TEXT, position INTEGER, created_at_ms INTEGER, updated_at_ms INTEGER);
CREATE TABLE project_roots(project_id TEXT, position INTEGER, path TEXT);
CREATE TABLE project_idempotency_keys(project_id TEXT);
CREATE TABLE threads(id TEXT PRIMARY KEY, cwd TEXT, archived INTEGER, title TEXT, project_id TEXT, source TEXT, rollout_path TEXT);
""")
db.execute("INSERT INTO projects VALUES (?,?,?,?,?,?)",(server_id,"Fixture","{}",0,1,1))
db.execute("INSERT INTO project_roots VALUES (?,?,?)",(server_id,0,str(project)))
db.execute("INSERT INTO threads VALUES (?,?,?,?,?,?,?)",(thread,str(project),0,"Fixture chat",server_id,"user",str(rollout)))
db.commit(); db.close()
db = sqlite3.connect(source / ".codex-global-state.sqlite")
db.execute("CREATE TABLE settings(scope TEXT,key TEXT,value TEXT,PRIMARY KEY(scope,key))")
settings = {
    "local-projects": {local_id: {"name":"Fixture","rootPaths":[str(project)],"createdAt":1,"updatedAt":1}},
    "project-order": [local_id],
    "app-server-project-id-by-legacy-project-id-by-host": {"local:"+str(source):{local_id:server_id}},
    "thread-project-assignments": {thread:{"projectKind":"local","projectId":local_id}},
    "projectless-thread-ids": [],
    "fixture-machine-preference": {"old": True}
}
for key,val in settings.items(): db.execute("INSERT INTO settings VALUES (?,?,?)",("global",key,json.dumps(val)))
db.commit(); db.close()

engine = pathlib.Path("desktop/EnginePackage.bat").read_text(encoding="ascii")
def unpack(text, dest):
    match = re.search(r"(?m)^::PAYLOAD ([A-Za-z0-9+/=]+)\r?$",text)
    assert match, "Missing embedded engine"
    with zipfile.ZipFile(io.BytesIO(base64.b64decode(match[1]))) as z:
        z.extractall(dest)
def prepare(name):
    work = root / name
    work.mkdir()
    unpack(engine,work)
    unpack((work / "Restore.template").read_text(encoding="ascii"),work)
    return work
def run(work,script,*args,env=None):
    cmd = ["powershell.exe","-NoLogo","-NoProfile","-NonInteractive","-ExecutionPolicy","Bypass","-File",str(work/script),*map(str,args)]
    subprocess.run(cmd,cwd=work,env=env,check=True,timeout=240)
backup_work=prepare("backup-engine")
destination=root / "backups"
run(backup_work,"Backup.ps1","-Profile",source,"-Destination",destination)
package=next(destination.glob("Codex-*"))
archive=package / "Codex-Backup.zip"
assert archive.is_file() and (package / "Codex-Restore.bat").is_file()
sha=hashlib.sha256(archive.read_bytes()).hexdigest().upper()
assert sha in (package / "Codex-Restore.bat").read_text(encoding="ascii")
with zipfile.ZipFile(archive) as z:
    manifest=json.loads(z.read("BackupData/manifest.json"))
    assert manifest["members"]==1 and manifest["activeRecords"]==1
def stage(name):
    work=prepare(name)
    shutil.copyfile(archive,work / "Codex-Backup.zip")
    launcher=work / "Codex-Restore.bat"
    launcher.write_text("@echo off\n")
    env=dict(os.environ,CODEX_PACKAGE_LAUNCHER=str(launcher),CODEX_PACKAGE_SHA256=sha)
    return work,env
verify_work,env=stage("verify-engine")
run(verify_work,"Restore.ps1","-VerifyOnly","-Profile",root/"unused-profile",env=env)
restore_work,env=stage("restore-engine")
target=root/"target-profile"
run(restore_work,"Restore.ps1","-Profile",target,"-Destination",root/"restored-workspaces",env=env)
db=sqlite3.connect(target/"state_1.sqlite")
assert db.execute("PRAGMA quick_check").fetchone()[0]=="ok"
row=db.execute("SELECT cwd,project_id,rollout_path FROM threads WHERE id=?",(thread,)).fetchone()
assert row and row[1]==server_id
assert pathlib.Path(row[0]).resolve()!=project.resolve()
assert (pathlib.Path(row[0])/"sample.txt").read_text(encoding="utf-8")=="synthetic project only"
assert pathlib.Path(row[2]).is_file()
assert db.execute("SELECT path FROM project_roots WHERE project_id=?",(server_id,)).fetchone()[0]==row[0]
db.close()
assert (project/"sample.txt").read_text(encoding="utf-8")=="synthetic project only"
print("PASS: synthetic profile backup, SHA-256, verification, restore, project files and chat associations.")

assert not (target/".codex-global-state.json").exists(), "Legacy global JSON was restored"
assert not (target/".codex-global-state.json.bak").exists(), "Legacy global JSON backup was restored"
with sqlite3.connect(target/".codex-global-state.sqlite") as db:
    assert db.execute("SELECT COUNT(*) FROM settings WHERE key='fixture-machine-preference'").fetchone()[0]==0
    assert db.execute("SELECT COUNT(*) FROM settings WHERE key='local-projects'").fetchone()[0]==1
print("PASS: safe global settings filtering.")

# Corrupt a JSONL record in a synthetic copy; update hash to test syntax checks independently.
bad_work,bad_env=stage("invalid-jsonl")
bad_archive=bad_work/"Codex-Backup.zip"
replacement=bad_work/"replacement.zip"
with zipfile.ZipFile(bad_archive) as src, zipfile.ZipFile(replacement,"w",compression=zipfile.ZIP_DEFLATED) as dst:
    changed=False
    for entry in src.infolist():
        data=src.read(entry)
        if entry.filename.startswith("BackupData/codex/sessions/") and entry.filename.endswith(".jsonl"):
            data=b'{"broken":'
            changed=True
        dst.writestr(entry,data)
assert changed, "Synthetic session missing from backup"
os.replace(replacement,bad_archive)
bad_env["CODEX_PACKAGE_SHA256"]=hashlib.sha256(bad_archive.read_bytes()).hexdigest().upper()
cmd=["powershell.exe","-NoLogo","-NoProfile","-NonInteractive","-ExecutionPolicy","Bypass","-File",str(bad_work/"Restore.ps1"),"-VerifyOnly","-Profile",str(root/"unused-invalid")]
bad=subprocess.run(cmd,cwd=bad_work,env=bad_env,timeout=240,capture_output=True,text=True,errors="replace")
assert bad.returncode!=0 and "Invalid JSON" in (bad.stdout+bad.stderr), bad.stdout+bad.stderr
assert not (root/"unused-invalid").exists()
print("PASS: malformed JSONL rejected without profile changes.")
