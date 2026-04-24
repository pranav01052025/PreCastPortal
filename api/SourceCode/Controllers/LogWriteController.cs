using Microsoft.AspNetCore.Mvc;
 



namespace SourceCode.Controllers
{
    public static class LogWriteController  
    {
   
        public static void SendErrorToText(string ErrorSource, string ErrorMessage)
        {
            var line = Environment.NewLine + Environment.NewLine;
            try
            {             
                string filepath = @"C:\log\";
                if (!Directory.Exists(filepath))
                {
                    Directory.CreateDirectory(filepath);
                }
                filepath = filepath + DateTime.Today.ToString("dd-MM-yy") + ".txt";   //Text File Name
                if (!System.IO.File.Exists(filepath))
                {
                    System.IO.File.Create(filepath).Dispose();
                }
                using (StreamWriter sw = System.IO.File.AppendText(filepath))
                {
                    string error = "Log Written Date:" + " " + DateTime.Now.ToString() ;
                    sw.WriteLine("-----------Exception Details on" + " " + DateTime.Now.ToString() + "-----------------");
                    sw.WriteLine(ErrorSource + ":" + ErrorMessage);
                    sw.WriteLine("--------------------------------*End*------------------------------------------");
                    sw.Flush();
                    sw.Close();
                }

            }
            catch (System.Exception e)
            {
                e.ToString();
            }
        }


        public static void SendLogToText(string methodName, string message)
        {
            var line = Environment.NewLine + Environment.NewLine;
            try
            {
                string filepath = @"C:\log\";
                if (!Directory.Exists(filepath))
                {
                    Directory.CreateDirectory(filepath);
                }
                filepath = filepath + DateTime.Today.ToString("dd-MM-yy") + ".txt";
                if (!System.IO.File.Exists(filepath))
                {
                    System.IO.File.Create(filepath).Dispose();
                }
                using (StreamWriter writer = new StreamWriter(filepath, true))
                {
                    string success = "Log Written Date:" + " " + DateTime.Now.ToString();
                    writer.WriteLine("-----------Info Details on" + " " + DateTime.Now.ToString() + "-----------------");
                    writer.WriteLine($"METHOD: {methodName} - Info: {message}");
                    writer.WriteLine("--------------------------------*End*------------------------------------------");
                    writer.Flush();
                    writer.Close();
                }
            }
            catch (System.Exception e)
            {
                e.ToString();
            }
        }


    }
}
