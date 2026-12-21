using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using FeedPandu.Backend;

namespace FeedPandu.UI
{
    /// <summary>Parent login: email + password, log in or create an account.</summary>
    public class LoginScreen
    {
        private readonly App app;
        private InputField email;
        private InputField password;
        private Text error;
        private Text buttonLabel;
        private Text switchLabel;
        private Button submit;
        private Button toggle;
        private bool signUpMode;
        private bool busy;

        public RectTransform Root { get; private set; }

        public LoginScreen(App app)
        {
            this.app = app;
        }

        public void Build(Transform parent)
        {
            Root = UiKit.NewRect("LoginScreen", parent);
            UiKit.Stretch(Root, 0f);

            Image card = UiKit.Panel(Root, "Card", UiKit.White, true);
            UiKit.Place(card.rectTransform, 80f, 380f, 920f, 1000f);

            Text brand = UiKit.Label(card.transform, "Brand", "Feed Pandu", 44, UiKit.InkSoft, TextAnchor.MiddleLeft);
            UiKit.Place(brand.rectTransform, 60f, 50f, 800f, 70f);

            Text title = UiKit.Label(card.transform, "Title", "Parent login", 68, UiKit.Ink, TextAnchor.MiddleLeft);
            UiKit.Place(title.rectTransform, 60f, 130f, 800f, 90f);

            Text lede = UiKit.Label(card.transform, "Lede", "Log in to play, and Pandu remembers your child's progress.", 34, UiKit.InkSoft, TextAnchor.UpperLeft);
            UiKit.Place(lede.rectTransform, 60f, 225f, 800f, 110f);

            Text emailLabel = UiKit.Label(card.transform, "EmailLabel", "Email", 30, UiKit.InkSoft, TextAnchor.MiddleLeft);
            UiKit.Place(emailLabel.rectTransform, 60f, 350f, 400f, 44f);
            email = UiKit.TextInput(card.transform, "Email", "parent@example.com", false);
            UiKit.Place(email.GetComponent<RectTransform>(), 60f, 396f, 800f, 104f);

            Text passLabel = UiKit.Label(card.transform, "PassLabel", "Password", 30, UiKit.InkSoft, TextAnchor.MiddleLeft);
            UiKit.Place(passLabel.rectTransform, 60f, 520f, 400f, 44f);
            password = UiKit.TextInput(card.transform, "Password", "At least 6 characters", true);
            UiKit.Place(password.GetComponent<RectTransform>(), 60f, 566f, 800f, 104f);

            error = UiKit.Label(card.transform, "Error", "", 30, UiKit.Red, TextAnchor.UpperLeft);
            UiKit.Place(error.rectTransform, 60f, 680f, 800f, 70f);

            submit = UiKit.TextButton(card.transform, "Submit", "Log in", UiKit.Green, UiKit.White, 42);
            UiKit.Place(submit.GetComponent<RectTransform>(), 60f, 750f, 800f, 116f);
            buttonLabel = UiKit.ButtonLabel(submit);

            switchLabel = UiKit.Label(card.transform, "SwitchLabel", "New here?", 30, UiKit.InkSoft, TextAnchor.MiddleLeft);
            UiKit.Place(switchLabel.rectTransform, 60f, 880f, 300f, 60f);
            toggle = UiKit.TextButton(card.transform, "Toggle", "Create a parent account", new Color(0f, 0f, 0f, 0f), UiKit.Green, 30);
            UiKit.Place(toggle.GetComponent<RectTransform>(), 320f, 872f, 540f, 76f);
            toggle.GetComponent<Image>().raycastTarget = true;

            submit.onClick.AddListener(Submit);
            toggle.onClick.AddListener(ToggleMode);
            Root.gameObject.SetActive(false);
        }

        public void Show()
        {
            Root.gameObject.SetActive(true);
            error.text = "";
            busy = false;
            SetMode(false);
        }

        public void Hide()
        {
            Root.gameObject.SetActive(false);
        }

        private void ToggleMode()
        {
            SetMode(!signUpMode);
        }

        private void SetMode(bool makeAccount)
        {
            signUpMode = makeAccount;
            if (buttonLabel != null) buttonLabel.text = makeAccount ? "Create account" : "Log in";
            switchLabel.text = makeAccount ? "Already set up?" : "New here?";
            UiKit.ButtonLabel(toggle).text = makeAccount ? "I already have an account" : "Create a parent account";
            error.text = "";
        }

        private void Submit()
        {
            if (busy) return;
            string mail = (email.text ?? "").Trim();
            string pass = password.text ?? "";
            if (mail.Length < 3 || !mail.Contains("@"))
            {
                error.text = "Add an email address.";
                return;
            }
            if (pass.Length < 6)
            {
                error.text = "Use a password of at least 6 characters.";
                return;
            }
            busy = true;
            buttonLabel.text = "One moment...";
            if (signUpMode) app.StartCoroutine(app.Backend.SignUp(mail, pass, OnAuthOk, OnAuthFail));
            else app.StartCoroutine(app.Backend.SignIn(mail, pass, OnAuthOk, OnAuthFail));
        }

        private void OnAuthOk(AuthSession session)
        {
            busy = false;
            password.text = "";
            app.OnSignedIn(session);
        }

        private void OnAuthFail(string message)
        {
            busy = false;
            SetMode(signUpMode);
            error.text = message;
        }
    }
}
