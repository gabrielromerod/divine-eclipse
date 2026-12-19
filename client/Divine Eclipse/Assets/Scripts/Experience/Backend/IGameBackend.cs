using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DivineEclipse.Arena;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    // Only this boundary can contact a host. Command replies and feed snapshots
    // use the existing JSON field names. No wallet keys enter the presentation.
    public interface IAuth
    {
        Task ConnectWallet();
        Task<ChallengeReply> Challenge(string wallet);
        Task Verify(string wallet,string challenge,string signature);
        void SignOut();
    }
    public interface IProfile
    {
        Task<Account> Me();
        Task SaveProfile(string name,string country,string avatar);
        Task CompleteTutorial();
        void SaveLesson(int step);
        void Acknowledge(string id);
    }
    public interface IWallet
    {
        Task<FaucetReply> Faucet();
        Task<QuoteReply> Quote(long amount);
        Task<ArmorReply> Armor(string id);
        Task<ArmorReply> SetLoadout(string id,long[] pieces);
        Task<IntentReply> PaymentIntent(string id);
        Task<PayReply> PaymentConfirm(string id,string reference);
    }
    public interface IMatchmaking
    {
        Task<QueueReply> Queue(long stake,bool fillBots,long[] pieces=null);
        Task LeaveQueue();
        Task<MatchReply> Match(string id);
        Task<ChampionsReply> Champions(string id);
        Task<ChampionsReply> Pick(string id,string champion);
    }
    public interface IMatch
    {
        Task Resume(string id,int lastSeq);
        Task Leave(string id,DepartureReview review);
        void Input(GroundPoint movement);
        void Attack(GroundPoint aim);
        void Ability(int slot,GroundPoint aim,bool assist);
        void ContractAccept(string contractId);
        void CoopPropose(string contractId,Dictionary<string,int> shares);
        void CoopRespond(string contractId,bool agree);
        void Step(float seconds);
        void Detach();
        void Checkpoint();
    }
    public interface IShop
    {
        Task<ShopRow[]> Shop();
        void ForgeStart(string purchaseId,long amount);
        void ForgeCancel();
    }
    public interface IRecords
    {
        Task<Receipt> Result(string id);
        Task<Receipt> Settlement(string id);
        Task<Receipt> Proof(Receipt receipt);
        Task<List<Activity>> Ledger(string id,int after);
        Task<List<Receipt>> History();
        Task<PantheonRow[]> Rankings();
    }
    public interface IGameBackend : IAuth,IProfile,IWallet,IMatchmaking,IMatch,IShop,IRecords,IDisposable
    {
        Task<RuleSet> Config();
        RuleSet Rules {get;}
        Account User {get;}
        MatchModel Current {get;}
        long Now {get;}
        Adapter Mode {get;}
        event Action Changed;
        event Action<string> Error;
    }
}
