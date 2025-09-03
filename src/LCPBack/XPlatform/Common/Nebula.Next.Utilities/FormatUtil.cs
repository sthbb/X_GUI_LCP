using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;

namespace Nebula.Next.Utilities
{
    public struct SystemTime
    {
        public ushort W_Year { get; set; }
        public ushort W_Month { get; set; }
        //private ushort W_DayOfWeek
        public ushort W_Day { get; set; }
        public ushort W_Hour { get; set; }
        public ushort W_Minute { get; set; }
        public ushort W_Second { get; set; }
        public ushort W_Millisecond { get; set; }
    }

    public static class FormatUtil
    { 
        #region - ConvertToDouble(string value) : string To double.
        public static double ConvertToDouble(string value)
        {
            double result;
            try
            {
                if (string.IsNullOrEmpty(value))
                    return 0;
                result = double.Parse(value);
            }
            catch
            {
                result = 0;
            }

            return result;
        }
        #endregion

        #region - ConvertToDouble(object value) : object To double.
        public static double ConvertToDouble(object value)
        {
            double result = 0; 

            try
            {
                string? strTemp = value.ToString();
                if (!string.IsNullOrEmpty(strTemp))
                {
                    result = double.Parse(strTemp);
                }
            }
            catch
            {
                result = 0;
            }

            return result;
        }
        #endregion

        #region - ConvertToInt(object value) : object To int.
        /// <summary>
        /// object ConvertToInt
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int ConvertToInt(object value)
        {
            int result;
            try
            {
                result = Convert.ToInt32(value);
            }
            catch
            {
                result = 0;
            }

            return result;
        }
        #endregion
        
    }
}
