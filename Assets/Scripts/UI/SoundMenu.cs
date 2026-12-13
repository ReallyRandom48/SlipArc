namespace Slip
{
    public sealed partial class Game
    {
        public WeaponSounds bank;
        public Item selectedSound = Item.Dart;
        public string SoundRow(int i)
        {
            switch (i)
            {
                case 0:
                    return "<    " + ItemNames.Labels[(int)selectedSound] + "    >";
                case 1:
                    return "Preview sound";
                case 2:
                    return "Edit in Audacity";
                case 3:
                    return "Reload and preview";
                default:
                    return "Back";
            }
        }
        void ChooseSound(bool hit, int direction)
        {
            if (cursor == 0 && !hit)
            {
                selectedSound = (Item)(1 + ((int)selectedSound - 1 + direction + 10) % 10);
                status = "";
                return;
            }
            if (!hit)
                return;
            if (cursor == 4)
            {
                Go(Page.Options);
                return;
            }
            if (bank == null)
            {
                status = "Audio unavailable";
                return;
            }
            if (cursor == 2)
            {
                status = bank.Edit(selectedSound);
                return;
            }
            if (cursor == 3 && !bank.Reload(selectedSound))
            {
                status = "Check WAV format. Previous sound kept.";
                return;
            }
            status = cursor == 3 ? "Reloaded" : "Playing " + ItemNames.Labels[(int)selectedSound];
            bank.Play(selectedSound);
        }
        void SoundInfo(ICanvas h)
        {
            h.Text(31, 351, 16, Mint, ItemNames.Help[(int)selectedSound]);
            h.Text(31, 380, 15, White, ItemNames.FileName(selectedSound));
            h.Text(31, 408, 14, Dim, "Export as 16-bit PCM WAV, up to 5 sec.");
            h.Text(31, 430, 14, Dim, "Replace the file and reload to hear edits.");
        }
    }
}
