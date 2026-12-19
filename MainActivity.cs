
using Android.App;
using Android.OS;
using Android.Content;
using Android.Speech;
using Android.Runtime;
using Android.Widget;
using Android.Views;
using System;
using System.Collections.Generic;

namespace VoiceChat
{
    [Activity(
        Label = "VoiceChat AI",
        MainLauncher = true,
        Exported = true
    )]
    public class MainActivity : Activity
    {
        TextView status;
        TextView answer;
        Button listenButton;
        TextToSpeech speaker;
        SpeechRecognizer recognizer;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            var layout = new LinearLayout(this)
            {
                Orientation = Orientation.Vertical
            };

            layout.SetPadding(30, 60, 30, 30);

            var heading = new TextView(this)
            {
                Text = "VOICECHAT AI",
                TextSize = 28
            };

            status = new TextView(this)
            {
                Text = "Your personal voice assistant",
                TextSize = 18
            };

            answer = new TextView(this)
            {
                Text = "Hello! I'm ready to help.",
                TextSize = 20
            };

            listenButton = new Button(this)
            {
                Text = "TAP TO TALK"
            };

            layout.AddView(heading);
            layout.AddView(status);
            layout.AddView(answer);
            layout.AddView(listenButton);

            SetContentView(layout);

            speaker = new TextToSpeech(
                this,
                new SpeechReady()
            );

            listenButton.Click += (s, e) => StartListening();
        }

        class SpeechReady : Java.Lang.Object,
            TextToSpeech.IOnInitListener
        {
            public void OnInit(OperationResult result)
            {
                // Speech engine initialization callback.
            }
        }

        void StartListening()
        {
            if (!SpeechRecognizer.IsRecognitionAvailable(this))
            {
                answer.Text = "Speech recognition unavailable.";
                return;
            }

            recognizer = SpeechRecognizer.CreateSpeechRecognizer(this);

            recognizer.SetRecognitionListener(
                new VoiceListener(this)
            );

            var intent = new Intent(
                RecognizerIntent.ActionRecognizeSpeech
            );

            intent.PutExtra(
                RecognizerIntent.ExtraLanguageModel,
                RecognizerIntent.LanguageModelFreeForm
            );

            intent.PutExtra(
                RecognizerIntent.ExtraLanguage,
                "en-US"
            );

            status.Text = "Listening...";
            recognizer.StartListening(intent);
        }

        public void ProcessVoice(string command)
        {
            answer.Text = "You said: " + command;

            if (command.ToLower().Contains("hello"))
            {
                Speak("Hello! How can I help you?");
            }
            else if (command.ToLower().Contains("time"))
            {
                Speak("The time is " +
                    DateTime.Now.ToShortTimeString());
            }
            else if (command.ToLower().Contains("open settings"))
            {
                StartActivity(
                    new Intent(Android.Provider.Settings.ActionSettings)
                );
            }
            else
            {
                Speak("I heard you. Your command is ready for the next stage.");
            }

            status.Text = "Ready";
        }

        void Speak(string message)
        {
            answer.Text = message;

            speaker?.Speak(
                message,
                QueueMode.Flush,
                null,
                "VoiceChatSpeech"
            );
        }

        class VoiceListener : Java.Lang.Object,
            IRecognitionListener
        {
            MainActivity activity;

            public VoiceListener(MainActivity owner)
            {
                activity = owner;
            }

            public void OnResults(Bundle results)
            {
                var matches = results.GetStringArrayList(
                    SpeechRecognizer.ResultsRecognition
                );

                if (matches != null && matches.Count > 0)
                    activity.ProcessVoice(matches[0]);
            }

            public void OnError([GeneratedEnum] SpeechRecognizerError error)
            {
                activity.status.Text = "Try speaking again.";
            }

            public void OnReadyForSpeech(Bundle p) { }
            public void OnBeginningOfSpeech() { }
            public void OnRmsChanged(float r) { }
            public void OnBufferReceived(byte[] b) { }
            public void OnEndOfSpeech() { }
            public void OnPartialResults(Bundle p) { }
            public void OnEvent(int e, Bundle p) { }
        }

        protected override void OnDestroy()
        {
            recognizer?.Destroy();
            speaker?.Stop();
            speaker?.Shutdown();
            base.OnDestroy();
        }
    }
}
