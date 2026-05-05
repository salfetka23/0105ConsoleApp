// Program.cs
using System;
using System.Collections.Generic;
using System.Windows.Input;

class Program
{
    static void Main(string[] args)
    {
        RemoteControl remote = new RemoteControl();

        Light livingRoomLight = new Light("Гостиная");
        LightOnCommand livingRoomLightOn = new LightOnCommand(livingRoomLight);
        LightOffCommand livingRoomLightOff = new LightOffCommand(livingRoomLight);

        Thermostat thermostat = new Thermostat();
        SetTemperatureCommand setTemp25 = new SetTemperatureCommand(thermostat, 25);
        SetTemperatureCommand setTemp22 = new SetTemperatureCommand(thermostat, 22);

        remote.SetCommand(0, livingRoomLightOn, livingRoomLightOff);
        remote.SetCommand(1, setTemp25, setTemp22);

        Console.WriteLine("\n=== Включение света ===");
        remote.OnButtonWasPressed(0);

        Console.WriteLine("\n=== Изменение температуры ===");
        remote.OnButtonWasPressed(1);

        Console.WriteLine("\n=== Отмена последней операции (температура) ===");
        remote.UndoButtonWasPressed();

        Console.WriteLine("\n=== Отмена предыдущей операции (свет) ===");
        remote.UndoButtonWasPressed();

        Console.WriteLine("\n=== Создание макрокоманды \"Ухожу из дома\" ===");
        List<ICommand> leavingHomeCommands = new List<ICommand>
        {
            livingRoomLightOff,
            new SetTemperatureCommand(thermostat, 18)
        };
        MacroCommand leavingHomeMacro = new MacroCommand(leavingHomeCommands);
        remote.SetCommand(2, leavingHomeMacro, new NoCommand());

        Console.WriteLine("Нажата кнопка макрокоманды:");
        remote.OnButtonWasPressed(2);

        Console.WriteLine("\n=== Отмена макрокоманды ===");
        remote.UndoButtonWasPressed();
    }
}