"""Check the actual Git index, even for files added with --force."""
import re, subprocess, sys
paths=subprocess.check_output(['git','ls-files','-z']).decode().split('\0')
blocked=re.compile(r'(^|/)(secrets?|presentation|evidence|infra|deploy|node_modules|com\.solana\.unity_sdk|SolanaUnitySDK|xNFT|\.ssh|\.aws|\.env(\..*)?|id_(rsa|ed25519).*|[^/]*keypair[^/]*\.json)(/|$)|\.(dll|mkv|flv|mpeg|mpg|mp4|m4v|webm|mov|avi|pem|key|p12|pfx|jks|keystore|mobileprovision|env|apk|aab|db(-.*)?|sqlite3?|zip|so)$',re.I)
for path in paths:
    if not path: continue
    if path=='server/.env.example':
        template=subprocess.check_output(['git','show',':'+path]).decode()
        if re.search(r'(?im)^\s*OperatorKey\s*=[ \t]*\S',template):sys.exit('Operator default must be empty')
    elif blocked.search(path):sys.exit('Restricted path in index: '+path)

# The standard Windows and Unix author paths can also occur in binary FBX strings.
for name in paths:
    if name.endswith('.fbx'):
        raw=subprocess.check_output(['git','show',':'+name])
        if any(marker in raw for marker in (b'/Users/',b'/home/',b'C:\\Users\\')):
            sys.exit('Local authoring path in '+name)
