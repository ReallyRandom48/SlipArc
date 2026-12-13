using System;
namespace Slip
{
    public sealed partial class Game
    {
        public string[] padLabels = { "Right trigger", "Left trigger", "Left bumper", "Right bumper", "A", "B", "X", "Y" };
        public string[] padActions = { "Thrust", "Brake", "Left airbrake", "Right airbrake", "Item", "Rear", "View", "Recover" };
        public int[] padMap = { 0, 1, 2, 3, 4, 5, 6, 7 };
        public int tier = 1;
        public bool pickups = true;
        public string[] classes = { "Pulse", "Vector", "Zenith" };
        public void RemapPad(int row, int direction)
        {
            int next = (padMap[row] + direction + 8) % 8;
            int other = Array.IndexOf(padMap, next);
            padMap[other] = padMap[row];
            padMap[row] = next;
        }
        float Button(PadInput p, int row)
        {
            switch (padMap[row])
            {
                case 0:
                    return p.gas;
                case 1:
                    return p.brake;
                case 2:
                    return p.left ? 1 : 0;
                case 3:
                    return p.right ? 1 : 0;
                case 4:
                    return p.fire ? 1 : 0;
                case 5:
                    return p.rear ? 1 : 0;
                case 6:
                    return p.cam ? 1 : 0;
                default:
                    return p.recover ? 1 : 0;
            }
        }
    }
}
