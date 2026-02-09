using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace streamerCompanion
{
    public class Pose
    {
        public string Image = "";
        //public string Audio = "";
    }
    public class Command
    {
        public string Image = "";
        public string Script = "";
        public string Access = "";
        public bool ViewerOnce = false;
        public int ViewerTimeout = 0;
        public int GlobalTimeout = 0;
        public bool Enabled = true;
        public List<string> Aliases = new List<string>();
        public List<string> Hotkey = new List<string>();


    }

    public class Bits
    {
        public string Name = "";
        public int From = 0;
        public int To = 0;
    }

    public class ScheduledMessage
    {
        public string Name = "";
        public int Timer = 0;
        public int MinLines = 0;
        public bool Enabled = true;
        public string Command = "";
        public string Image = "";
    }

    public class Subs
    {
        public string Name = "";
        public int From = 0;
        public int To = 0;
        public string Tier = "";
    }

    public class Trigger
    {
        public string Name = "";
        public string Filename = "";
        public bool Enabled = true;
        public string Command = "";
        public string Message = "";
        public string Image = "";
    }

    public class MascotImage
    {
        public string Image = "";
        public int MouthHeight = 0;
        public int Time = 0;
    }

    public class MascotAudio
    {
        public List<string> Audio = new List<string>();
        public float Volume = 1.0f;
    }

    public class MascotStyle
    {
        public int MascotMaxWidth = 0;
    }

    class Mascot
    {
        public List<MascotImage> Images = new List<MascotImage>();
        public List<MascotAudio> Audios = new List<MascotAudio>();
        public List<MascotStyle> Styles = new List<MascotStyle>();
    }

    public class Rewards
    {
        public string Name;
    }

    public class JsonData
    {
        public string ClientId = "";
        public string ClientSecret = "";
        public string TwitchChannel = "";
        public string TwitchOAUTH = "";
        public string TwitchBotChannel = "";
        public string TwitchBotOAUTH = "";
        public string ClientOAuth = "";
        public bool UseChatbot = false;
        public string CurrentMascot = "";
        public string AlignMascot = "";
        public string HostMessage = "";
        public string AutohostMessage = "";
        public string FollowMessage = "";
        public int MinBits = 0;
        public bool AutoShoutout = false;
        public int AutoShoutoutTime = 10;
        public string ShoutoutAccess = "";
        public float GlobalVolume = 1.0f;
        public Style Styles;
        public Dictionary<string, List<string>> Activities;
        public Enabled Enabled;
        public Dictionary<string, Command> Commands;
        public Dictionary<string, List<string>> Messages;
        public Dictionary<string, Pose> PoseMapping;
        public List<string> Bots;
        public List<ScheduledMessage> ScheduledMessages;
        public List<Bits> CustomBits;
        public List<Subs> CustomSubs;
        public List<Rewards> CustomRewards;
        public List<Trigger> Watchdog;
    }

    public class Enabled
    {
        public bool new_chatter = true;
        public bool greet = true;
        public bool follow = true;
        public bool raid = true;
        public bool host = true;
        public bool autohost = true;
        public bool sub = true;
        public bool resub = true;
        public bool subgift = true;
        public bool anonsubgift = true;
        public bool bits = true;
        public bool lurk = true;
        public bool shoutout = true;
    }

    public class Style
    {
        public string BackgroundColor = "";
        public string BorderColor = "";
        public int BorderWidth = 0;
        public int BorderRadius = 0;
        public string BorderStrokeColor = "";
        public string TextFontFamily = "";
        public int TextSize = 0;
        public int TextWeight = 0;
        public string TextColor = "";
        public int HighlightTextSize = 0;
        public int HighlightTextSpacing = 0;
        public string HighlightTextColor = "";
        public string HighlightTextStrokeColor = "";
        public string HighlightTextShadowColor = "";
        public int HighlightTextShadowOffset = 0;
    }

    public class MascotData
    {
        public Dictionary<string, MascotImage> mascotImages;
        public Dictionary<string, MascotAudio> mascotAudio;
        public MascotStyle mascotStyles;
    }

    public class Settings
    {
        public static JsonData json_settings;
        public static MascotData mascot_data;
        public static string twitch_client_id = "";
        public static List<string> commonBots = new List<string>() {"nightbot", "streamlabs", "streamelements", "stay_hydrated_bot", "botisimo", "wizebot",
                           "moobot" };

        public static void Save()
        {
            File.Delete("settings.bak");
            File.Move("settings.json", "settings.bak");
            using (StreamWriter r = new StreamWriter("settings.json"))
            {
                string jsonString = JsonConvert.SerializeObject(json_settings, Formatting.Indented);
                r.Write(jsonString);
                r.Flush();

            }
            //string jsonString = JsonConvert.SerializeObject(json_settings, Formatting.Indented);
        }

        public Settings()
        {
            using (StreamReader r = new StreamReader("settings.json"))
            {
                string jsonString = r.ReadToEnd();

                json_settings = JsonConvert.DeserializeObject<JsonData>(jsonString);
            }


            using (StreamReader r = new StreamReader("mascots//" + json_settings.CurrentMascot + "//mascot.json"))
            {
                string jsonString = r.ReadToEnd();
                mascot_data = JsonConvert.DeserializeObject<MascotData>(jsonString);
            }
        }

        public string GetClientID()
        {
            return twitch_client_id;
        }

        public string GetClientOAuth()
        {
            return json_settings.ClientOAuth;
        }
    }
}
