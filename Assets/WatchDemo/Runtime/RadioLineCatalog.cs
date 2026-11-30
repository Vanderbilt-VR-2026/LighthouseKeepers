using UnityEngine;
namespace LighthouseKeepers.WatchDemo
{
    // Plain recordings retain their GUID when replaced by human voice with the same filenames.
    public sealed class RadioLineCatalog : ScriptableObject
    {
        [Tooltip("Temporary production mode: show readable lines without playing narration or PA static.")]
        public bool captionsOnly = true;
        [Min(1)] public float readingWordsPerSecond = 2.6f;
        [Min(1)] public float minimumReadingSeconds = 4;
        [Min(1)] public float maximumReadingSeconds = 18;
        public AudioClip[] lines;
        public bool HasLine(int id) => id>=200
            ? LighthouseKeepers.Core.Progression.StoryVoiceCatalog.Get(id) is {Antagonist:false} line && LighthouseKeepers.Core.Progression.StoryVoiceAvailability.Enabled(line.id) && !string.IsNullOrWhiteSpace(line.text)
            : ValidCue(id) && id>0 && !string.IsNullOrWhiteSpace(Caption(id));
        public float PresentationSeconds(int id)=>PresentationSecondsFor(id,captionsOnly);
        public float PresentationSecondsFor(int id,bool textOnly)
        {
            if(!HasLine(id))return 0;
            if(!textOnly)return Line(id)?Line(id).length:0;
            string text=CaptionFor(id,true);int words=0;bool inWord=false;
            foreach(char c in text){bool next=!char.IsWhiteSpace(c);if(next&&!inWord)words++;inWord=next;}
            return Mathf.Clamp(1+words/Mathf.Max(1,readingWordsPerSecond),minimumReadingSeconds,Mathf.Max(minimumReadingSeconds,maximumReadingSeconds));
        }
        readonly System.Collections.Generic.Dictionary<int,AudioClip> extra=new();
        public const int LastLegacyLine=104;
        public const int LastLine=LighthouseKeepers.Core.Progression.StoryVoiceCatalog.LastCue;
        public static bool ValidCue(int id)=>id>=0&&id<=LastLegacyLine||StoryVoiceBridge.RadioCue(id);
        public string[] subtitles;
        public Vector2[] pauseCenters;
        public string Caption(int id)=>CaptionFor(id,captionsOnly);
        public string CaptionFor(int id,bool textOnly)=>textOnly&&KeeperStrings.Has("caption.production."+id)?KeeperStrings.Get("caption.production."+id):RecordedCaption(id);
        public string RecordedCaption(int id)=>id>=200?LighthouseKeepers.Core.Progression.StoryVoiceCatalog.Get(id)?.text??"":id>=19&&id<=LastLegacyLine?KeeperStrings.Get("radio."+id):subtitles!=null&&id>0&&id<=subtitles.Length?subtitles[id-1]:"";
        public Vector2 Pauses(int id)=>pauseCenters!=null&&id>0&&id<=pauseCenters.Length?pauseCenters[id-1]:new Vector2(-10,-10);
        public AudioClip Line(int id){if(id>=200){var line=LighthouseKeepers.Core.Progression.StoryVoiceCatalog.Get(id);if(line==null||line.Antagonist||!LighthouseKeepers.Core.Progression.StoryVoiceAvailability.Enabled(line.id))return null;if(!extra.TryGetValue(id,out var storyClip)){storyClip=Resources.Load<AudioClip>(line.resource);extra[id]=storyClip;}return storyClip;}if(id>0&&id<=lines.Length)return lines[id-1];if(id<19||id>LastLegacyLine)return null;if(!extra.TryGetValue(id,out var clip)){clip=Resources.Load<AudioClip>("MasterRadio/"+KeeperStrings.Get("radio.file."+id));extra[id]=clip;}return clip;}
    }
}
