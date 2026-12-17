using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Sound, the server in use and signing out.</summary>
    public sealed class SettingsScreen : MenuScreen
    {
        const string SoundKey = "divine.sound";

        /// <summary>Applies the saved sound choice. Called once when the menu starts.</summary>
        public static void ApplySaved() => AudioListener.volume = PlayerPrefs.GetInt(SoundKey, 1);

        protected override void Build()
        {
            Card.style.width = 600; Card.style.backgroundColor = ArmorTheme.Ink;
            Card.Add(Ui.Words("Ajustes", 28, ArmorTheme.Gold, 14, FontStyle.Bold));
            Card.Add(Ui.Words("Servidor: " + ServerAddress.Http, 15, ArmorTheme.Muted, 4));
            Card.Add(Ui.Words(Session.SignedIn ? "Billetera: " + Session.Wallet : "Sin sesión", 15, ArmorTheme.Muted, 4));
            Card.Add(Ui.Words("Idioma: español", 15, ArmorTheme.Muted, 14));

            var sound = Ui.Action("", false);
            void Label() => sound.text = AudioListener.volume > 0 ? "Sonido: activado" : "Sonido: apagado";
            sound.clicked += () =>
            {
                PlayerPrefs.SetInt(SoundKey, AudioListener.volume > 0 ? 0 : 1); PlayerPrefs.Save();
                ApplySaved(); Label();
            };
            Label();
            Card.Add(sound);
            var guide = Ui.Action("Cómo se juega", false);
            guide.clicked += () => Flow.Go(new GuideScreen());
            var server = Ui.Action("Cambiar de servidor", false);
            server.clicked += () => { Session.Logout(); Flow.Go(new ServerScreen()); };
            var leave = Ui.Action("Cerrar sesión", false);
            leave.clicked += () => { Session.Logout(); Flow.Go(new ServerScreen()); };
            var back = Ui.Action("Volver", false);
            back.clicked += () => Flow.Go(Session.SignedIn ? new HomeScreen() : new ServerScreen());
            Card.Add(guide); Card.Add(server); Card.Add(leave); Card.Add(back); Card.Add(Message);
        }
    }
}
