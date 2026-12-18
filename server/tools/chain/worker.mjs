// Server-private stdio adapter. No listener. A single .NET worker owns all broadcasts.
// Never echo request data, wallet challenges, signed wires, environment or RPC diagnostics.
import {createInterface} from 'node:readline';
import bs58 from 'bs58';
import {check} from './layout.mjs';
import {ephemeral,verify,prepare,complete} from './transactions.mjs';
import {baseCommit} from './commit-proof.mjs';
import {evidence} from './evidence.mjs';
import {base,rollup,guard,receipt,read,funds,findDeposit} from './rpc.mjs';

const errors=new Set(['TRANSACTION_MISMATCH','TOKEN_MISMATCH','PROGRAM_MISMATCH','COMMIT_MISMATCH',
  'SIGNER_FORBIDDEN','SIGNER_PERMISSIONS','INVALID_SIGNER','WRONG_CLUSTER','PROGRAM_UNAVAILABLE',
  'WRONG_VALIDATOR','VALIDATOR_UNAVAILABLE','TREASURY_MISMATCH','INCOMPLETE_ACCOUNTS','BAD_LAYOUT','PROOF_MISMATCH',
  'UNSUPPORTED_JOB','INVALID_WIRE','MESSAGE_MISMATCH','INVALID_SIGNATURE','TICKET_EXPIRED']);

async function run({action,job:q,wire,response,signature,height}) {
  const c=ephemeral(q)?rollup:base;
  if(action==='complete'){
    try{return complete(q,wire,response);}catch{throw Error('INVALID_SIGNATURE');}
  }
  await guard(c===rollup && action!=='commit');
  switch(action){
    case 'inspect':return read(q);
    case 'funds':return funds();
    case 'find':return findDeposit(q);
    case 'prepare':return prepare(c,q);
    case 'status':return {status:await receipt(c,signature,height)};
    case 'commit':return baseCommit(base,rollup,read,q,signature,wire);
    case 'evidence':return evidence(c,q,signature,wire,read);
    case 'broadcast':{
      const tx=verify(q,wire);
      check(bs58.encode(tx.signature)===signature,'INVALID_SIGNATURE');
      const status=await receipt(c,signature,height);
      if(status!=='missing')return {status};
      const sig=await c.sendRawTransaction(tx.serialize(),{skipPreflight:false,maxRetries:0,preflightCommitment:'confirmed'});
      check(sig===signature,'INVALID_SIGNATURE');
      return {status:'pending'};
    }
    default:throw Error('UNSUPPORTED_JOB');
  }
}

if(process.argv[2]!=='devnet-stdio')process.exit(2);
for await(const line of createInterface({input:process.stdin,terminal:false})){
  try {
    const result=await run(JSON.parse(line));
    process.stdout.write(JSON.stringify(result)+'\n');
  } catch(error) {
    const code=errors.has(error.message)?error.message:'CHAIN_UNAVAILABLE';
    process.stdout.write(JSON.stringify({error:code})+'\n');
  }
}
