using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Timers;
using Timer = System.Timers.Timer;

namespace WoojerOSC
{
    public static class Presets
    {
        public static Dictionary<string, Action<float, float, float>> PresetHaptics = new()
        {
            {"shotgun_r", shotgun_r},
            {"pistol_r", pistol_r },
            {"rifle_r", rifle_r },
            {"grab_r", grab_r },
            {"shotgun_l", shotgun_l},
            {"pistol_l", pistol_l },
            {"rifle_l", rifle_l },
            {"grab_l", grab_l },
            {"shower", shower },
            {"flame_hit", flame_hit },
        };

        public static Dictionary<string, MixingSampleProvider> presetMixers = new();

        public static void shotgun_r(float intensity = 1.0f,
                                    float duration = 1.0f,
                                    float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 50f,
                Pan = (float)Math.Sin((angleX+90)*(Math.PI/180.0)),
                Volume = intensity
            };

            NewMixer("shotgun_r");
            presetMixers["shotgun_r"].AddMixerInput(sine);

            var startTime = DateTime.Now;
            var timer = new Timer();
            timer.Interval = 10;
            timer.Elapsed += (s, e) =>
            {
                sine.Frequency += 1f;

                Console.WriteLine(sine.Frequency);
                if (sine.Frequency >= 80f)
                {
                    timer.Stop();
                    timer.Dispose();
                    StopMixer("shotgun_r");
                }
            };
            timer.Start();
        }

        public static void pistol_r(float intensity = 1.0f,
                            float duration = 1.0f,
                            float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 100f,
                Pan = (float)Math.Sin((angleX + 90) * (Math.PI / 180.0)),
                Volume = intensity
            };

            NewMixer("pistol_r");
            presetMixers["pistol_r"].AddMixerInput(sine);

            var startTime = DateTime.Now;
            var timer = new Timer();
            timer.Interval = 10;
            timer.Elapsed += (s, e) =>
            {
                sine.Frequency += 2f;

                Console.WriteLine(sine.Frequency);
                if (sine.Frequency >= 180f)
                {
                    timer.Stop();
                    timer.Dispose();
                    StopMixer("pistol_r");
                }
            };
            timer.Start();
        }

        public static void rifle_r(float intensity = 1.0f,
                            float duration = 1.0f,
                            float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 80f,
                Pan = (float)Math.Sin((angleX + 90) * (Math.PI / 180.0)),
                Volume = intensity
            };

            NewMixer("rifle_r");
            presetMixers["rifle_r"].AddMixerInput(sine);

            var startTime = DateTime.Now;
            var timer = new Timer();
            timer.Interval = 10;
            timer.Elapsed += (s, e) =>
            {
                sine.Frequency += 1f;

                Console.WriteLine(sine.Frequency);
                if (sine.Frequency >= 110f)
                {
                    timer.Stop();
                    timer.Dispose();
                    StopMixer("rifle_r");
                }
            };
            timer.Start();
        }

        public static void grab_r(float intensity = 1.0f,
                            float duration = 1.0f,
                            float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 260f,
                Pan = (float)Math.Sin((angleX + 90) * (Math.PI / 180.0)),
                Volume = intensity / 5f
            };

            NewMixer("grab_r");
            presetMixers["grab_r"].AddMixerInput(sine);

            var timer = new Timer();
            timer.Interval = 150;
            timer.Elapsed += (s, e) =>
            {
                StopMixer("grab_r");
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        public static void shotgun_l(float intensity = 1.0f,
                                    float duration = 1.0f,
                                    float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 50f,
                Pan = (float)Math.Sin((angleX - 90) * (Math.PI / 180.0)),
                Volume = intensity
            };

            NewMixer("shotgun_r");
            presetMixers["shotgun_r"].AddMixerInput(sine);

            var startTime = DateTime.Now;
            var timer = new Timer();
            timer.Interval = 10;
            timer.Elapsed += (s, e) =>
            {
                sine.Frequency += 1f;

                Console.WriteLine(sine.Frequency);
                if (sine.Frequency >= 80f)
                {
                    timer.Stop();
                    timer.Dispose();
                    StopMixer("shotgun_r");
                }
            };
            timer.Start();
        }

        public static void pistol_l(float intensity = 1.0f,
                            float duration = 1.0f,
                            float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 100f,
                Pan = (float)Math.Sin((angleX - 90) * (Math.PI / 180.0)),
                Volume = intensity
            };

            NewMixer("pistol_r");
            presetMixers["pistol_r"].AddMixerInput(sine);

            var startTime = DateTime.Now;
            var timer = new Timer();
            timer.Interval = 10;
            timer.Elapsed += (s, e) =>
            {
                sine.Frequency += 2f;

                Console.WriteLine(sine.Frequency);
                if (sine.Frequency >= 180f)
                {
                    timer.Stop();
                    timer.Dispose();
                    StopMixer("pistol_r");
                }
            };
            timer.Start();
        }

        public static void rifle_l(float intensity = 1.0f,
                            float duration = 1.0f,
                            float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 80f,
                Pan = (float)Math.Sin((angleX - 90) * (Math.PI / 180.0)),
                Volume = intensity
            };

            NewMixer("rifle_r");
            presetMixers["rifle_r"].AddMixerInput(sine);

            var startTime = DateTime.Now;
            var timer = new Timer();
            timer.Interval = 10;
            timer.Elapsed += (s, e) =>
            {
                sine.Frequency += 1f;

                Console.WriteLine(sine.Frequency);
                if (sine.Frequency >= 110f)
                {
                    timer.Stop();
                    timer.Dispose();
                    StopMixer("rifle_r");
                }
            };
            timer.Start();
        }

        public static void grab_l(float intensity = 1.0f,
                            float duration = 1.0f,
                            float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 260f,
                Pan = (float)Math.Sin((angleX - 90) * (Math.PI / 180.0)),
                Volume = intensity / 5f
            };

            NewMixer("grab_r");
            presetMixers["grab_r"].AddMixerInput(sine);

            var timer = new Timer();
            timer.Interval = 150;
            timer.Elapsed += (s, e) =>
            {
                StopMixer("grab_r");
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        public static void shower(float intensity = 1.0f,
                                  float duration = 1.0f,
                                  float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 200f,
                Volume = intensity / 3f,
                Pan = (float)Math.Sin(angleX * (Math.PI / 180.0))
            };

            NewMixer("shower");
            presetMixers["shower"].AddMixerInput(sine);

            var stopTimer = new Timer(5000);
            stopTimer.Elapsed += (s, e) =>
            {
                StopMixer("shower");
                stopTimer.Stop();
                stopTimer.Dispose();
            };
            //stopTimer.Start();
        }

        public static void flame_hit(float intensity = 1.0f,
                                  float duration = 1.0f,
                                  float angleX = 0.0f)
        {
            var sine = new SineProvider()
            {
                Frequency = 50f,
                Volume = 1f,
                Pan = 0
            };

            NewMixer("flame_hit");
            presetMixers["flame_hit"].AddMixerInput(sine);

            var stopTimer = new Timer(500);
            stopTimer.Elapsed += (s, e) =>
            {
                StopMixer("flame_hit");
                stopTimer.Stop();
                stopTimer.Dispose();
            };
            //stopTimer.Start();
        }

        private static void NewMixer(string presetName)
        {
            if (!presetMixers.ContainsKey(presetName) || presetMixers[presetName] == null)
            {
                presetMixers[presetName] = new MixingSampleProvider(WaveFormat.CreateIeeeFloatWaveFormat(Program.sampleRate, 2))
                {
                    ReadFully = true
                };
                Program.mixer.AddMixerInput(presetMixers[presetName]);
            }
            else
                presetMixers[presetName].RemoveAllMixerInputs();
        }

        public static void StopMixer(string presetName)
        {
            try
            {
                if (presetMixers.ContainsKey(presetName) && presetMixers[presetName] != null)
                {
                    try
                    {
                        presetMixers[presetName].RemoveAllMixerInputs();
                        Program.mixer.RemoveMixerInput(presetMixers[presetName]);
                        presetMixers.Remove(presetName);
                    }
                    catch (Exception _) { }
                }
            }
            catch (Exception _) { }
        }
    }
}
