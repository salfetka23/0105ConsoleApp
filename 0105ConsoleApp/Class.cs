// Class.cs
using System;
using System.Collections.Generic;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class NoCommand : ICommand
{
    public void Execute() { }
    public void Undo() { }
}

public class Light
{
    private string _location;
    public bool IsOn { get; private set; }

    public Light(string location)
    {
        _location = location;
        IsOn = false;
    }

    public void On()
    {
        IsOn = true;
        Console.WriteLine($"{_location} свет включен");
    }

    public void Off()
    {
        IsOn = false;
        Console.WriteLine($"{_location} свет выключен");
    }
}

public class LightOnCommand : ICommand
{
    private Light _light;

    public LightOnCommand(Light light)
    {
        _light = light;
    }

    public void Execute()
    {
        _light.On();
    }

    public void Undo()
    {
        _light.Off();
    }
}

public class LightOffCommand : ICommand
{
    private Light _light;

    public LightOffCommand(Light light)
    {
        _light = light;
    }

    public void Execute()
    {
        _light.Off();
    }

    public void Undo()
    {
        _light.On();
    }
}

public class Thermostat
{
    private int _temperature;
    public int Temperature => _temperature;

    public Thermostat()
    {
        _temperature = 22;
        Console.WriteLine($"Термостат инициализирован с температурой {_temperature}°C");
    }

    public void SetTemperature(int temp)
    {
        _temperature = temp;
        Console.WriteLine($"Температура термостата установлена на {_temperature}°C");
    }
}

public class SetTemperatureCommand : ICommand
{
    private Thermostat _thermostat;
    private int _newTemperature;
    private int _previousTemperature;

    public SetTemperatureCommand(Thermostat thermostat, int temperature)
    {
        _thermostat = thermostat;
        _newTemperature = temperature;
    }

    public void Execute()
    {
        _previousTemperature = _thermostat.Temperature;
        _thermostat.SetTemperature(_newTemperature);
    }

    public void Undo()
    {
        _thermostat.SetTemperature(_previousTemperature);
    }
}

public class MacroCommand : ICommand
{
    private List<ICommand> _commands;

    public MacroCommand(List<ICommand> commands)
    {
        _commands = commands;
    }

    public void Execute()
    {
        Console.WriteLine("--- Выполнение макрокоманды ---");
        foreach (var command in _commands)
        {
            command.Execute();
        }
    }

    public void Undo()
    {
        Console.WriteLine("--- Отмена макрокоманды ---");
        for (int i = _commands.Count - 1; i >= 0; i--)
        {
            _commands[i].Undo();
        }
    }
}

public class RemoteControl
{
    private ICommand[] _onCommands;
    private ICommand[] _offCommands;
    private Stack<ICommand> _undoHistory;

    public RemoteControl()
    {
        _onCommands = new ICommand[7];
        _offCommands = new ICommand[7];
        _undoHistory = new Stack<ICommand>();

        ICommand noCommand = new NoCommand();
        for (int i = 0; i < 7; i++)
        {
            _onCommands[i] = noCommand;
            _offCommands[i] = noCommand;
        }
    }

    public void SetCommand(int slot, ICommand onCommand, ICommand offCommand)
    {
        _onCommands[slot] = onCommand;
        _offCommands[slot] = offCommand;
    }

    public void OnButtonWasPressed(int slot)
    {
        _onCommands[slot].Execute();
        _undoHistory.Push(_onCommands[slot]);
    }

    public void OffButtonWasPressed(int slot)
    {
        _offCommands[slot].Execute();
        _undoHistory.Push(_offCommands[slot]);
    }

    public void UndoButtonWasPressed()
    {
        if (_undoHistory.Count > 0)
        {
            ICommand lastCommand = _undoHistory.Pop();
            lastCommand.Undo();
        }
        else
        {
            Console.WriteLine("Нет команд для отмены");
        }
    }
}