using UnityEngine;

namespace Ilhado
{
    public sealed class BoatSpec
    {
        public string kind;
        public string title;
        public bool feminine;
        public float beam;
        public float length;
        public float draft;
        public float keel;
        public float board;
        public float mass;
        public float top;
        public float accel;
        public float reverse;
        public float glide;
        public float turn;
        public float grip;
        public float bank;
        public float plane;
        public float hop;
        public float health;
        public float tank;
        public float tankSeconds;
        public int trunkWidth;
        public int trunkHeight;
        public int holdWidth;
        public int holdHeight;
        public int seats;
        public bool deck;
        public float chase;
        public float chaseRise;
        public float motorPitch;
        public float run;
    }

    public static class BoatBook
    {
        public const string any = "barco";
        public const string row = "bote";
        public const string speed = "lancha";
        public const string sail = "veleiro";
        public const string trawler = "traineira";
        public const string ski = "moto_agua";
        public const string motorItem = "motor_popa";
        public const string rowItem = "bote_kit";
        public const float rowTank = 14f;

        public static readonly BoatSpec[] all =
        {
            new BoatSpec { kind = row, title = "Bote", beam = 1.58f, length = 4f, draft = 0.22f, keel = 0.24f, board = 0.42f, mass = 260f, top = 8.5f, accel = 4f, reverse = 2.4f, glide = 0.55f, turn = 1.5f, grip = 5f, bank = 2f, plane = 0.25f, hop = 0.5f, health = 320f, tank = rowTank, tankSeconds = 620f, trunkWidth = 5, trunkHeight = 3, seats = 3, chase = 5f, chaseRise = 1.2f, motorPitch = 1.35f, run = 5f },
            new BoatSpec { kind = ski, title = "Moto Aquática", feminine = true, beam = 1.18f, length = 3.1f, draft = 0.25f, keel = 0.3f, board = 0.45f, mass = 380f, top = 21f, accel = 11.5f, reverse = 3.5f, glide = 0.5f, turn = 2.5f, grip = 12f, bank = 9f, plane = 0.5f, hop = 1.5f, health = 380f, tank = 24f, tankSeconds = 620f, trunkWidth = 3, trunkHeight = 2, seats = 2, chase = 4.9f, chaseRise = 1.35f, motorPitch = 1.3f, run = 9f },
            new BoatSpec { kind = speed, title = "Lancha", feminine = true, beam = 2.4f, length = 7f, draft = 0.45f, keel = 0.47f, board = 0.85f, mass = 1300f, top = 23f, accel = 8f, reverse = 4f, glide = 0.34f, turn = 1.5f, grip = 13f, bank = 5f, plane = 0.55f, hop = 1.25f, health = 700f, tank = 70f, tankSeconds = 760f, trunkWidth = 8, trunkHeight = 5, seats = 4, chase = 7.9f, chaseRise = 1.9f, motorPitch = 0.92f, run = 9f },
            new BoatSpec { kind = sail, title = "Veleiro", beam = 2.9f, length = 8.8f, draft = 0.7f, keel = 1.65f, board = 0.8f, mass = 2600f, top = 11f, accel = 1.9f, reverse = 1.2f, glide = 0.14f, turn = 0.85f, grip = 7f, bank = 0f, plane = 0f, health = 850f, trunkWidth = 9, trunkHeight = 6, seats = 4, deck = true, chase = 11f, chaseRise = 2.9f, motorPitch = 1f, run = 5f },
            new BoatSpec { kind = trawler, title = "Traineira", feminine = true, beam = 4.5f, length = 13.6f, draft = 1.2f, keel = 1.7f, board = 1f, mass = 9000f, top = 8f, accel = 1.7f, reverse = 2.6f, glide = 0.2f, turn = 0.55f, grip = 6f, bank = 0f, plane = 0f, health = 2000f, tank = 160f, tankSeconds = 2400f, trunkWidth = 8, trunkHeight = 5, holdWidth = 12, holdHeight = 10, seats = 6, deck = true, chase = 15f, chaseRise = 4.4f, motorPitch = 0.6f, run = 4f }
        };

        public static BoatSpec Of(string kind)
        {
            for (int i = 0; i < all.Length; i++) if (all[i].kind == kind) return all[i];
            return null;
        }

        public static string Voucher(string kind) => kind == row ? rowItem : "vale_" + kind;

        public static string FromVoucher(string item)
        {
            for (int i = 0; i < all.Length; i++) if (Voucher(all[i].kind) == item) return all[i].kind;
            return null;
        }
    }

    public static class SeaWind
    {
        public static Vector3 Now()
        {
            Vector3 felt = FireWind.now;
            float force = felt.magnitude;
            return force < 0.01f ? Vector3.forward * 4f : felt / force * Mathf.Lerp(4.5f, 15f, Mathf.Clamp01((force - 0.6f) / 3.9f));
        }

        public static string Name(Vector3 way)
        {
            float angle = Mathf.Repeat(Mathf.Atan2(-way.x, -way.z) * Mathf.Rad2Deg + 22.5f, 360f);
            switch ((int)(angle / 45f))
            {
                case 0: return "norte";
                case 1: return "nordeste";
                case 2: return "leste";
                case 3: return "sudeste";
                case 4: return "sul";
                case 5: return "sudoeste";
                case 6: return "oeste";
                default: return "noroeste";
            }
        }
    }
}
