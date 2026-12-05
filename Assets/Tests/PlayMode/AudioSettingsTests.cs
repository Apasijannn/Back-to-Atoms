#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Urai.Tests
{
    public class AudioSettingsTests
    {
        const string MusicKey="atoms.music";
        const string EffectsKey="atoms.sfx";
        const float Tolerance=.00001f;

        float previousMusic;
        float previousEffects;
        SettingsPanel settings;

        [UnitySetUp]
        public IEnumerator OpenSettings()
        {
            previousMusic=PlayerPrefs.GetFloat(MusicKey,float.NaN);
            previousEffects=PlayerPrefs.GetFloat(EffectsKey,float.NaN);
            PlayerPrefs.SetFloat(MusicKey,.5f);
            PlayerPrefs.SetFloat(EffectsKey,.75f);

            yield return DestroyAudio();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/MainMenu.unity",new LoadSceneParameters(LoadSceneMode.Single));
            settings=Object.FindFirstObjectByType<MainMenuController>().settingsPanel;
            settings.Open();
        }

        [UnityTearDown]
        public IEnumerator RestoreSettings()
        {
            yield return DestroyAudio();
            RestorePref(MusicKey,previousMusic);
            RestorePref(EffectsKey,previousEffects);
        }

        [Test]
        public void MusicSliderUsesDecibelsAndKeepsItsMaximum()
        {
            CheckVolume(settings.music,SourceFor(Sfx.Instance.music),MusicKey,.5f,.5f,.1f);
        }

        [Test]
        public void EffectsSliderUsesDecibelsAndKeepsItsMaximum()
        {
            CheckVolume(settings.effects,SourceFor(null),EffectsKey,.75f,1f,.31622777f);
        }

        [Test]
        public void NewlyStartedLoopUsesSavedEffectsVolume()
        {
            Sfx.Loop(Sfx.Kind.Torch,true);
            var torch=SourceFor(Sfx.Instance.torch);
            Assert.That(torch.isPlaying,Is.True);
            Assert.That(torch.volume,Is.EqualTo(.55f*.31622777f).Within(Tolerance));
        }

        [Test]
        public void EffectsSliderUpdatesRunningLoopsWithoutStoppingThem()
        {
            settings.effects.value=1f;
            Sfx.Loop(Sfx.Kind.Torch,true);
            Sfx.Loop(Sfx.Kind.Blender,true);
            var torch=SourceFor(Sfx.Instance.torch);
            var blender=SourceFor(Sfx.Instance.blender);

            settings.effects.value=0f;
            Assert.That(torch.volume,Is.Zero);
            Assert.That(blender.volume,Is.Zero);
            Assert.That(torch.isPlaying,Is.True);
            Assert.That(blender.isPlaying,Is.True);

            settings.effects.value=.5f;
            Assert.That(torch.volume,Is.EqualTo(.055f).Within(Tolerance));
            Assert.That(blender.volume,Is.EqualTo(.055f).Within(Tolerance));
        }

        static void CheckVolume(Slider slider,AudioSource source,string key,float saved,float maximum,float initialGain)
        {
            Assert.That(slider.value,Is.EqualTo(saved),"The panel must show the saved slider position");
            Assert.That(source.volume,Is.EqualTo(maximum*initialGain).Within(Tolerance),"Startup must use the same curve");

            slider.value=1f;
            Assert.That(source.volume,Is.EqualTo(maximum).Within(Tolerance));
            slider.value=.75f;
            Assert.That(source.volume,Is.EqualTo(maximum*.31622777f).Within(Tolerance),"75% is -10 dB relative to maximum");
            slider.value=.5f;
            Assert.That(source.volume,Is.EqualTo(maximum*.1f).Within(Tolerance),"50% is -20 dB relative to maximum");
            slider.value=.25f;
            Assert.That(source.volume,Is.EqualTo(maximum*.031622777f).Within(Tolerance),"25% is -30 dB relative to maximum");
            Assert.That(PlayerPrefs.GetFloat(key),Is.EqualTo(.25f),"Store the slider position, not the gain");
            slider.value=0f;
            Assert.That(source.volume,Is.Zero,"0% must be exactly silent");
        }

        static AudioSource SourceFor(AudioClip clip) => Sfx.Instance.GetComponents<AudioSource>().Single(source => source.clip==clip);

        static IEnumerator DestroyAudio()
        {
            if (Sfx.Instance) Object.Destroy(Sfx.Instance.gameObject);
            yield return null;
        }

        static void RestorePref(string key,float previous)
        {
            if (float.IsNaN(previous)) PlayerPrefs.DeleteKey(key);
            else PlayerPrefs.SetFloat(key,previous);
        }
    }
}
#endif
