using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>One page of the menu. It builds its content each time it is shown.</summary>
    public abstract class MenuScreen
    {
        protected Flow Flow;
        protected VisualElement Card;
        protected Label Message;
        bool open;

        public void Show(Flow flow)
        {
            Flow = flow;
            open = true;
            Card = Ui.Card();
            Message = Ui.Error("");
            Build();
            Card.Add(Message);
            flow.Place(Card);
        }

        /// <summary>The screen stopped being shown: loops that poll the server must end.</summary>
        public void Close() => open = false;

        protected bool Open => open;

        protected abstract void Build();

        protected void Fail(System.Exception error)
        {
            if (!open) return;
            Message.text = error is ApiException api ? api.Friendly : error.Message;
        }

        /// <summary>Runs a server call from a button, showing any refusal on the screen.</summary>
        protected async void Run(System.Func<Awaitable> work)
        {
            Message.text = "";
            try { await work(); }
            catch (System.Exception error) { Fail(error); }
        }
    }

    /// <summary>The menu's router: puts one screen at a time in the middle of the window.</summary>
    public sealed class Flow
    {
        readonly VisualElement root;
        MenuScreen current;

        public Flow(VisualElement root)
        {
            this.root = root;
            root.style.flexGrow = 1; root.style.backgroundColor = Ui.Ink;
            root.style.alignItems = Align.Center; root.style.justifyContent = Justify.Center;
        }

        public void Go(MenuScreen next)
        {
            current?.Close();
            root.Clear();
            current = next;
            next.Show(this);
        }

        public void Place(VisualElement card) => root.Add(card);
    }
}
