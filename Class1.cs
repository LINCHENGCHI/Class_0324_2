using System;

public class Manager
{
	public  DateTime Startup;

	public Manager()
	{
		Startup = DateTime.Now;
	}
	public DateTime GetStartup()
	{	//不允許更改唯讀欄位
		return Startup;
    }
}
