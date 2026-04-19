using Rocket.API;
using Rocket.API.Serialisation;
using Rocket.Core;
using Rocket.Core.Logging;
using Rocket.Core.Plugins;
using Rocket.Unturned.Chat;
using Rocket.Unturned.Player;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RoleToggle
{
    public class RoleTogglePlugin : RocketPlugin<RoleToggleConfiguration>
    {
        public static RoleTogglePlugin Instance { get; private set; }

        protected override void Load()
        {
            Instance = this;
            Rocket.Core.Logging.Logger.Log("Duty is load\nDeveloper discord:makcarosh");
        }

        protected override void Unload()
        {
            Instance = null;
            Rocket.Core.Logging.Logger.Log("Duty is unload\nDeveloper discord:makcarosh");
        }
    }

    public class RoleToggleConfiguration : IRocketPluginConfiguration
    {
        public List<DutyToggleEntry> Toggles { get; set; }
        public string NotFoundMessage { get; set; }
        public string EnabledMessage { get; set; }
        public string DisabledMessage { get; set; }

        public void LoadDefaults()
        {
            Toggles = new List<DutyToggleEntry>
            {
                new DutyToggleEntry
                {
                    DisplayName = "Хелпер",
                    EnabledGroup = "helper",
                    DisabledGroup = "helperoff"
                },
                new DutyToggleEntry
                {
                    DisplayName = "Модератор",
                    EnabledGroup = "moder",
                    DisabledGroup = "moderoff"
                },
                new DutyToggleEntry
                {
                    DisplayName = "Администратор",
                    EnabledGroup = "admin",
                    DisabledGroup = "adminoff"
                }
            };

            NotFoundMessage = "У вас нет ни одной группы, которую можно переключить через duty.";
            EnabledMessage = "{1} включил права: {0}";
            DisabledMessage = "{1} выключил права: {0}";
        }
    }

    public class DutyToggleEntry
    {
        public string DisplayName { get; set; }
        public string EnabledGroup { get; set; }
        public string DisabledGroup { get; set; }
    }

    public class DutyCommand : IRocketCommand
    {
        public string Name => "duty";
        public string Help => "Переключить duty-статус по первой найденной группе";
        public string Syntax => "/duty";
        public List<string> Aliases => new List<string>();
        public List<string> Permissions => new List<string>(); 
        public AllowedCaller AllowedCaller => AllowedCaller.Player;

        public void Execute(IRocketPlayer caller, string[] command)
        {
            UnturnedPlayer player = (UnturnedPlayer)caller;
            RocketPlayer rocketPlayer = new RocketPlayer(player.Id);
            RoleToggleConfiguration config = RoleTogglePlugin.Instance.Configuration.Instance;

            var groups = R.Permissions.GetGroups(player, false);

            DutyToggleEntry matchedToggle = null;
            bool hasEnabledGroup = false;
            bool hasDisabledGroup = false;

            foreach (var toggle in config.Toggles)
            {
                if (toggle == null || string.IsNullOrWhiteSpace(toggle.EnabledGroup))
                    continue;

                bool currentHasEnabled = groups.Any(g =>
                    g != null &&
                    !string.IsNullOrWhiteSpace(g.Id) &&
                    g.Id.Equals(toggle.EnabledGroup, StringComparison.OrdinalIgnoreCase));

                bool currentHasDisabled = !string.IsNullOrWhiteSpace(toggle.DisabledGroup) && groups.Any(g =>
                    g != null &&
                    !string.IsNullOrWhiteSpace(g.Id) &&
                    g.Id.Equals(toggle.DisabledGroup, StringComparison.OrdinalIgnoreCase));

                if (currentHasEnabled || currentHasDisabled)
                {
                    matchedToggle = toggle;
                    hasEnabledGroup = currentHasEnabled;
                    hasDisabledGroup = currentHasDisabled;
                    break;
                }
            }

            if (matchedToggle == null)
            {
                UnturnedChat.Say(player, config.NotFoundMessage);
                return;
            }

            string displayName = string.IsNullOrWhiteSpace(matchedToggle.DisplayName)
                ? matchedToggle.EnabledGroup
                : matchedToggle.DisplayName;

            if (hasEnabledGroup)
            {
                R.Permissions.RemovePlayerFromGroup(matchedToggle.EnabledGroup, rocketPlayer);

                if (!string.IsNullOrWhiteSpace(matchedToggle.DisabledGroup) && !hasDisabledGroup)
                {
                    R.Permissions.AddPlayerToGroup(matchedToggle.DisabledGroup, rocketPlayer);
                }

                ChatManager.say(string.Format(config.DisabledMessage, displayName, player.CharacterName), UnityEngine.Color.white);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(matchedToggle.DisabledGroup) && hasDisabledGroup)
                {
                    R.Permissions.RemovePlayerFromGroup(matchedToggle.DisabledGroup, rocketPlayer);
                }

                R.Permissions.AddPlayerToGroup(matchedToggle.EnabledGroup, rocketPlayer);

                ChatManager.say(string.Format(config.EnabledMessage, displayName, player.CharacterName), UnityEngine.Color.white);
            }
        }
    }
}
