using System;

namespace RemoteCar{
    class RemoteControlCar{
        
        int distance = 0;
        int battery = 100;
        
        static RemoteControlCar Buy(){
            return new RemoteControlCar();
        }
        
        string DistanceDisplay(){
            return "Driven "+this.distance+ " meters";
        }
        
        string BatteryDisplay(){
            return this.battery > 0 ? "Battery at "+ this.battery+"%" : "Battery empty !!";
        }
        
        void Drive(){
            this.distance += 20;
            this.battery -=1;
        }

        public static void Main(string[] args){
            var car = RemoteControlCar.Buy();
            car.Drive();
            car.Drive();
            Console.WriteLine(car.BatteryDisplay());
            Console.WriteLine(car.DistanceDisplay());
        }
    }
}