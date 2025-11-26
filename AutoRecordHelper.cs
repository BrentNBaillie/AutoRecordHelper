using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WindowsInput;

public class AutoRecordHelper
{
	[DllImport("User32.dll")]
	static extern int SetForegroundWindow(IntPtr point);

	public static void Main()
	{
		const int hourToSeconds = 60 * 60;
		const int minuteToSeconds = 60;

		const string hotKey = "%\\";

		Console.Write("Hours: ");
		int hours = int.Parse(Console.ReadLine());
		Console.Write("Minutes: ");
		int minutes = int.Parse(Console.ReadLine());
		Console.Write("Seconds: ");
		int seconds = int.Parse(Console.ReadLine());

		int time = (hours * hourToSeconds + minutes * minuteToSeconds + seconds) * 1000;

		Process[] OBSps = Process.GetProcessesByName("obs64");
		Process OBS = OBSps.First();
		IntPtr obs = OBS.MainWindowHandle;

		Process[] Cps = Process.GetProcessesByName("chrome");
		Process Chrome = Cps.First();
		IntPtr chr = Chrome.MainWindowHandle;

		InputSimulator inputSim = new();
		
		if (OBS is not null)
		{
			Console.Clear();
			for (int i = 10; i >=1; i--)
			{
				Console.Write(i);
				Thread.Sleep(1000);
				Console.Clear();
			}

			SetForegroundWindow(chr);
			Thread.Sleep(200);
			inputSim.Keyboard.KeyDown(WindowsInput.Native.VirtualKeyCode.SPACE);
			Thread.Sleep(70);
			inputSim.Keyboard.KeyUp(WindowsInput.Native.VirtualKeyCode.SPACE);

			Thread.Sleep(100);

			SetForegroundWindow(obs);
			Thread.Sleep(100);
			SendKeys.SendWait(hotKey);

			Console.WriteLine($"Recording will be done by: {DateTime.Now.AddMilliseconds(time)}");

			Thread.Sleep(time);

			SetForegroundWindow(obs);
			Thread.Sleep(100);
			SendKeys.SendWait(hotKey);

			Thread.Sleep(100);

			SetForegroundWindow(chr);
			Thread.Sleep(200);
			inputSim.Keyboard.KeyDown(WindowsInput.Native.VirtualKeyCode.SPACE);
			Thread.Sleep(70);
			inputSim.Keyboard.KeyUp(WindowsInput.Native.VirtualKeyCode.SPACE);

			Console.WriteLine("Recording Finished");
			Console.ReadKey();
		}
	}
}