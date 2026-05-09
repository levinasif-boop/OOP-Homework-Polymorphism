using System;

namespace מטלה_3___אסיף_לוין
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --- בדיקת שאלה 1 ---
            Account reg = new Account(101, 1000);
            VipAccount vip = new VipAccount(102, 1000);

            Console.WriteLine("Testing regular account withdrawal of 2000:");
            reg.Withdraw(2000); // ידפיס שלא ניתן

            Console.WriteLine("Testing VIP account withdrawal of 2000:");
            vip.Withdraw(2000); // יאפשר (יתרה תהיה -1000)

            Console.WriteLine("\n--- Testing Aircraft Management ---\n");

            // --- בדיקת שאלה 2 ---
            Aircraft[] hangar = new Aircraft[4];
            hangar[0] = new PassengerPlane("ELAL1", 30000, 200);
            hangar[1] = new PassengerPlane("FLY2", 35000, 150);
            hangar[2] = new FighterJet("TOPGUN1", 45000, true);
            hangar[3] = new FighterJet("TOPGUN2", 50000, true);

            foreach (Aircraft craft in hangar)
            {
                craft.PrintStatus();

                // בדיקה אם האובייקט הוא מטוס קרב וביצוע המרה
                if (craft is FighterJet fighter)
                {
                    fighter.FireMissile();
                }
            }
        }
    }

    public class Account
    {
        protected int accountNumber;
        protected double balance;

        public Account(int accountNumber, double initialBalance)
        {
            this.accountNumber = accountNumber;
            this.balance = initialBalance;
        }

        public virtual void Withdraw(double amount)
        {
            if (balance - amount >= 0)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawal succeeded. New balance: {balance}");
            }
            else
            {
                Console.WriteLine("Not enough money");
            }
        }
    }

    public class VipAccount : Account
    {
        public VipAccount(int accountNumber, double initialBalance) : base(accountNumber, initialBalance) { }

        public override void Withdraw(double amount)
        {
            // VIP allowed overdraft up to -5000
            if (balance - amount >= -5000)
            {
                balance -= amount;
                Console.WriteLine($"VIP withdrawal succeeded. New balance: {balance}");
            }
            else
            {
                Console.WriteLine("Not enough money (VIP Limit exceeded)");
            }
        }
    }

    public class Aircraft
    {
        public string flightNumber;
        public int altitude;

        public Aircraft(string flightNumber, int altitude)
        {
            this.flightNumber = flightNumber;
            this.altitude = altitude;
        }

        public virtual void PrintStatus()
        {
            Console.WriteLine($"Flight: {flightNumber}, Altitude: {altitude}");
        }
    }

    public class PassengerPlane : Aircraft
    {
        public int passengersCount;

        public PassengerPlane(string flightNumber, int altitude, int passengers) : base(flightNumber, altitude)
        {
            passengersCount = passengers;
        }

        public override void PrintStatus()
        {
            Console.WriteLine($"[Passenger Plane] ID: {flightNumber}, Alt: {altitude}, Passengers: {passengersCount}");
        }
    }

    public class FighterJet : Aircraft
    {
        public bool missilesLoaded;

        public FighterJet(string flightNumber, int altitude, bool armed) : base(flightNumber, altitude)
        {
            missilesLoaded = armed;
        }

        public override void PrintStatus()
        {
            Console.WriteLine($"[Fighter Jet] ID: {flightNumber}, Alt: {altitude}, Armed: {missilesLoaded}");
        }

        public void FireMissile()
        {
            if (missilesLoaded)
            {
                Console.WriteLine("!Missile Fired");
                missilesLoaded = false;
            }
            else
            {
                Console.WriteLine("No missiles loaded");
            }
        }
    }
}
