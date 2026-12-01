using SmartHomeController;

namespace SmartHomeController
{

    public class SmartHomeController
    {
        // The controller keeps a list of devices. It never needs to know
        // which KIND of device is in the list: they are all SmartDevices.
        private List<SmartDevice> devices = new List<SmartDevice>();


        private DeviceStorage storage = new DeviceStorage(Path.Combine(AppContext.BaseDirectory, "devices.csv"));

        // Public properties
        public int DeviceCount
        {
            get { return devices.Count; }
        }

        // Methods
        public void AddDevice(SmartDevice device)
        {
            if (device == null)
            {
                throw new ArgumentNullException(nameof(device));
            }

            if (HasDevice(device.DeviceID))
            {
                throw new ArgumentException(
                    $"A device with ID {device.DeviceID} already exists.");
            }
            devices.Add(device);
        }

        public bool HasDevice(int deviceID)
        {
            int recordIndex = GetRecordIndex(deviceID);
            if (recordIndex == -1)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private int GetRecordIndex(int deviceID)
        {
            for (int indexNo = 0; indexNo < devices.Count; indexNo++)
            {
                if (devices[indexNo].DeviceID == deviceID)
                {
                    return indexNo;
                }
            }
            // Otherwise the device was not found, so return -1 to indicate that
            return -1;
        }

        public bool RemoveDevice(int deviceID)
        {
            int index = GetRecordIndex(deviceID);
            if (index < 0)
            {
                return false;
            }

            devices.RemoveAt(index);
            return true;
        }

        public bool TurnOn(int deviceID)
        {
            int index = GetRecordIndex(deviceID);
            if (index < 0)
            {
                return false;
            }

            devices[index].TurnOn();
            return true;
        }

        public bool TurnOff(int deviceID)
        {
            int index = GetRecordIndex(deviceID);
            if (index < 0)
            {
                return false;
            }

            devices[index].TurnOff();
            return true;
        }

        public void TurnAllOn()
        {
            foreach (SmartDevice device in devices)
            {
                device.TurnOn();
            }
        }

        public void TurnAllOff()
        {
            foreach (SmartDevice device in devices)
            {
                device.TurnOff();
            }
        }       

        // GetStatus() is within all subclasses and in the superclass.
        // One call, a different result for each kind of device: polymorphism
        public void ShowAllStatus()
        {
            foreach (SmartDevice device in devices)
            {
                device.GetStatus();
            }
        }

        private void AddStarterDevices()
        {
            AddDevice(new SmartLight(75, "Warm white", 1, "Lounge light", true));
            AddDevice(new SmartSpeaker(30, false, 2, "Kitchen speaker", true));

            AddDevice(new SmartThermostat(3, "Hall thermostat", true, 19.5, 21));
            AddDevice(new SmartSecurityCamera(4, "Front door camera", true, "1080p", true));
        }

        private void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== SMART HOME MENU =====");
            Console.WriteLine("1. Show all devices");
            Console.WriteLine("2. Turn a device on");
            Console.WriteLine("3. Turn a device off");
            Console.WriteLine("4. Turn all devices on");
            Console.WriteLine("5. Turn all devices off");
            Console.WriteLine("6. Add a device");
            Console.WriteLine("7. Remove a device");
            Console.WriteLine("0. Exit");
        }

        // Read menu choice
        private int ReadChoice(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                int value;

                if (!int.TryParse(input, out value))
                {
                    Console.WriteLine("Please type a whole number.");
                }
                else if (value < min || value > max)
                {
                    Console.WriteLine($"Please type a number from {min} to {max}.");
                }
                else
                {
                    return value;
                }
            }
        }

        private void SwitchDeviceStatus(bool turnOn)
        {

            int index = ReadWholeNumber("deviceID = ");
            if (index < 0)
            {
                Console.WriteLine($"Device with ID {index} not found.");
                return;
            }
            if (turnOn)
            {
                devices[index-1].TurnOn();
                Console.WriteLine($"Device {devices[index-1].DeviceName} turned ON.");
            }
            else
            {
                devices[index-1].TurnOff();
                Console.WriteLine($"Device {devices[index-1].DeviceName} turned OFF.");
            }
        }

        private int ReadWholeNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int parsedNumber))
                {
                    return parsedNumber;
                }

                Console.WriteLine("Please type a whole number.");
            }
        }

        private string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? trimmedInput = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(trimmedInput))
                {
                    return trimmedInput;
                }

                Console.WriteLine("Please type something.");
            }
        }

        private bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                switch (Console.ReadLine()?.Trim().ToLower())
                {
                    case "y":
                        return true;
                    case "n":
                        return false;
                    default:
                        Console.WriteLine("Please type y or n.");
                        break;
                }
            }
        }


        // Add a new device to the device list
        private void AddNewDevice()
        {
            Console.WriteLine("1. Light  2. Thermostat  3. Speaker  4. Security camera");
            int type = ReadChoice("What kind of device? ", 1, 4);
            int id = ReadWholeNumber("Device ID: ");

            if (HasDevice(id))
            {
                Console.WriteLine($"There is already a device with ID {id}.");
                return;
            }

            string name = ReadText("Device name: ");
            bool on = ReadYesNo("Switch it on now? (y/n): ");

            try
            {
                SmartDevice device = CreateDevice(type, id, name, on);
                AddDevice(device);
                Console.WriteLine($"Added:  + device.GetStatus()");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Could not add the device: " + ex.Message);
            }
        }

        private SmartDevice CreateDevice(int type, int id, string name, bool on)
        {
            switch (type)
            {
                case 1:
                    double brightness = ReadWholeNumber("Brightness (0 to 100): ");
                    string colour = ReadText("Colour: ");
                    return new SmartLight(brightness, colour, id, name, on);
                case 2:
                    double current = ReadWholeNumber("Current temperature: ");
                    double target = ReadWholeNumber("Target temperature: ");
                    return new SmartThermostat(id, name, on, current, target);
                case 3:
                    int volume = ReadWholeNumber("Volume (0 to 100): ");
                    bool playing = ReadYesNo("Is music playing? (y/n): ");
                    return new SmartSpeaker(volume, playing, id, name, on);
                default:
                    string resolution = ReadText("Resolution (720p, 1080p or 4K): ");
                    bool recording = ReadYesNo("Is it recording? (y/n): ");
                    return new SmartSecurityCamera(id, name, on, resolution, recording);
            }
        }

        private void RemoveOneDevice()
        {
            int id = ReadWholeNumber("Device ID: ");

            if (RemoveDevice(id))
            {
                Console.WriteLine($"Device {id} has been removed.");
            }
            else
            {
                Console.WriteLine($"There is no device with ID {id}.");
            }
        }

        private void LoadDevices()
        {
            Console.WriteLine($"Device file: {storage.FilePath}");

            if(storage.FileExists() == true)
            {
                List<SmartDevice> loadDevices = storage.Load();

                foreach (SmartDevice device in loadDevices)
                {
                    AddDevice(device);
                }
                Console.WriteLine($"Loaded devices from file");
            } else
            {
                AddStarterDevices();
                Console.WriteLine($"There was no file located. Sample recorded added.");
            }
        }


        // Main controlling logic
        static void Main(string[] args)
        {
            try
            {
                SmartHomeController controller = new SmartHomeController();
                controller.LoadDevices();




                bool running = true;
                while (running)
                {
                    controller.ShowMenu();
                    int choice = controller.ReadChoice("Choose an option: ", 0, 7);

                    switch (choice)
                    {
                        case 7:
                            controller.RemoveOneDevice();
                            break;
                        case 6:
                            controller.AddNewDevice();
                            break;
                        case 3:
                            controller.SwitchDeviceStatus(false);
                            break;
                        case 2:
                            controller.SwitchDeviceStatus(true);
                            break;
                        case 1:
                            controller.ShowAllStatus();
                            break;
                        case 0:
                            running = false;
                            break;
                    }
                }
                // User has selected 0 and code exists from the while loop
                // Running has become equal to false which then stops the loop
                Console.WriteLine("Goodbye!");           
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Rejected: " + ex.Message);
            }
        }
    }
}

