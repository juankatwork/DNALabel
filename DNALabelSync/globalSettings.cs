using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace DNALabelSync
{
    [Serializable]
    public class GlobalSettings
    {
        private string m_AssemblyLine;
        private string m_ModelNumber;
        private string m_WorkDirectory;
        private string m_PrinterName;
        private string m_CurrLabelOutput;
        private string m_CurrLabelSize;
        private bool m_DoNotPrint;
        private string m_Label3x2Url = @"http://api.labelary.com/v1/printers/8dpmm/labels/3x2/0/";
        private string m_Label6x4Url = @"http://api.labelary.com/v1/printers/8dpmm/labels/6x4/0/";
        private String m_CurrentPrintOption;
        private bool m_UseIronPrintPDFLibrary;

        [CategoryAttribute("General Configuration"), DescriptionAttribute("Connection String")]
        public string ConnectionString { set; get; }
        [CategoryAttribute("General Configuration"), DescriptionAttribute("Label Directory")]
        public string WorkDirectory
        {
            set { m_WorkDirectory = value; }
            get { return m_WorkDirectory; }
        }
        [CategoryAttribute("General Configuration"), DescriptionAttribute("Label 3x2 Url")]
        public string Label3x2Url
        {
            get { return m_Label3x2Url; }
            set {  m_Label3x2Url = value;}
        }

        [CategoryAttribute("General Configuration"), DescriptionAttribute("Label 4x6 Url")]
        public string Label6x4Url
        {
            get { return m_Label6x4Url; }
            set { m_Label6x4Url = value; }
        }
        [CategoryAttribute("Daily Configuration"), DescriptionAttribute("Assembly Line")]
        public string AssemblyLine
        {
            set { m_AssemblyLine = value; }
            get { return m_AssemblyLine; }
        }
        [CategoryAttribute("Daily Configuration"), DescriptionAttribute("Model Number")]
        public string ModelNumber
        {
            set { m_ModelNumber = value; }
            get { return m_ModelNumber; }
        }
        [CategoryAttribute("Daily Configuration"), DescriptionAttribute("Printer Name")]
        public string PrinterName
        {
            set { m_PrinterName = value; }
            get { return m_PrinterName; }
        }
        [CategoryAttribute("Daily Configuration"), DescriptionAttribute("Suppress Printing")]
        public bool SuppressPrinting
        {
            set { m_DoNotPrint = value; }
            get { return m_DoNotPrint; }
        }

        [CategoryAttribute("Daily Configuration"), DescriptionAttribute("Use Iron Print PDF")]
        public bool UsuIronPrintPDF
        {
            set { m_UseIronPrintPDFLibrary = value; }
            get { return m_UseIronPrintPDFLibrary; }
        }
        [CategoryAttribute("Daily Configuration"), DescriptionAttribute("Test Mode")]
        public bool TestMode
        {
            get;set;
        }


        [Browsable(true)]
        [DefaultValue("Standard3x2")]
        [CategoryAttribute("Daily Configuration")]
        [TypeConverter(typeof(LabelOptions))]
        public string CurrentLabelOutput
        {
            get { return m_CurrLabelOutput; }
            set { m_CurrLabelOutput = value; }
        }

        [Browsable(true)]
        [DefaultValue("PDFPrinter")]
        [CategoryAttribute("Daily Configuration")]
        [TypeConverter(typeof(PrintOptions))]
        public string CurrentPrintOption
        {
            get { return m_CurrentPrintOption; }
            set { m_CurrentPrintOption = value; }
        }

        [Browsable(true)]
        [DefaultValue("3x2")]
        [CategoryAttribute("Daily Configuration")]
        [TypeConverter(typeof(LabelSize))]
        public string CurrentLabelSize
        {
            get { return m_CurrLabelSize; }
            set { m_CurrLabelSize = value; }
        }

        [CategoryAttribute("Business Central"), DescriptionAttribute("Environment")]
        public string BCEnvironment
        {
            set; get;
        }
        [CategoryAttribute("Business Central"), DescriptionAttribute("Tenant Id")]
        public string BCTenantId
        {
            set; get;
        }
        [CategoryAttribute("Business Central"), DescriptionAttribute("Company Id")]
        public string BCCompanyId
        {
            set; get;
        }
        [CategoryAttribute("Business Central"), DescriptionAttribute("Client Id")]
        public string BCClientId
        {
            set; get;
        }
        [CategoryAttribute("Business Central"), DescriptionAttribute("Client Secret")]
        public string BCClientSecret
        {
            set; get;
        }
        [CategoryAttribute("Business Central"), DescriptionAttribute("Access Token")]
        public string AccessToken { set; get; }

        [CategoryAttribute("Business Central"), DescriptionAttribute("Access Token Expiration")]
        public DateTime AccessTokenExpiration { set; get; }
        [CategoryAttribute("Business Central"), DescriptionAttribute("Refresh Interval")]
        public int ReFreshTokenInterval { set; get; }

    }
   
    [Serializable]
    public class GlobalSettingsMgr
    {
        private const String _configFileName = "GlobalSettings.bin";

        public bool ReadSettings(ref  GlobalSettings settings)
        {
            IFormatter frmtr = new BinaryFormatter();
            IsolatedStorageFile isoStore =
                IsolatedStorageFile.GetStore(IsolatedStorageScope.User | IsolatedStorageScope.Assembly, null, null);
            Stream stream = null;
            try
            {
                // check if file exists
                string[] fileNames = isoStore.GetFileNames(_configFileName);
                if (fileNames.Length > 0)
                {

                    //isoStore.DeleteFile(_configFileName); 

                    stream =
                       new IsolatedStorageFileStream(_configFileName, FileMode.Open, isoStore);

                    settings = (GlobalSettings)frmtr.Deserialize(stream);
                    stream.Close();
                }
                else
                {
                    //file doesn't exist
                    settings = null;
                }
            }
            catch (Exception)
            {
                // file may be corrupted or inaccessable, try to delete and continue with defaults
                try
                {
                    isoStore.DeleteFile(_configFileName);

                }
                catch
                {
                    return false;
                }
            }
            finally
            {


                if (!(stream == null))
                    stream.Close();
            }

            return true;
        }

        public bool ReadSettings(ref GlobalSettings settings, string filePath)
        {
            IFormatter frmtr = new BinaryFormatter();
            Stream stream = null;
            try
            {
                stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                settings = (GlobalSettings)frmtr.Deserialize(stream);
                stream.Close();
                return true;
            }
            catch (Exception ex)
            {
                throw new System.Exception("Failed to read settings from file:" + filePath + "." + ex.Message);
            }
            finally
            {
                if (!(stream == null))
                    stream.Close();
            }
        }

        public bool SaveSettings(GlobalSettings settings, string filePath)
        {
            Stream stream = null;
            try
            {
                IFormatter frmtr = new BinaryFormatter();
                stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                frmtr.Serialize(stream, settings);
                stream.Close();
                return true;
            }
            catch (Exception ex)
            {
                throw new System.Exception("Failed to save settings to file:" + filePath + "." + ex.Message);
            }
            finally
            {
                if (!(stream == null))
                    stream.Close();
            }
        }


        public bool SaveSettings(GlobalSettings settings)
        {
            IsolatedStorageFile isoStore =
             IsolatedStorageFile.GetStore(IsolatedStorageScope.User | IsolatedStorageScope.Assembly, null, null);
            // IsolatedStorageFile.GetUserStoreForApplication();
            Stream stream = null;
            try
            {
                IFormatter frmtr = new BinaryFormatter();
                stream = new IsolatedStorageFileStream(_configFileName, FileMode.Create, isoStore);
                frmtr.Serialize(stream, settings);
                stream.Close();
                return true;
            }
            catch (Exception)
            {
                try
                {
                    isoStore.DeleteFile(_configFileName);
                }
                catch
                {
                    return false;
                }

                return false;
            }
            finally
            {


                if (!(stream == null))
                    stream.Close();
            }
        }
    }
    class LabelOptions : System.ComponentModel.StringConverter
    {
        public override System.ComponentModel.TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            return new StandardValuesCollection(new string[] {"Standard3x2",
                                                 "6x4UPC",
                                                 "3x2ModelSerial"});

        }
        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            //true means show a combobox
            return true;
        }

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }
    }

    class LabelSize : System.ComponentModel.StringConverter
    {
        public override System.ComponentModel.TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            return new StandardValuesCollection(new string[] {"3x2",
                                                 "4x6"
                                                 });

        }
        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            //true means show a combobox
            return true;
        }

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }
    }

    class PrintOptions : System.ComponentModel.StringConverter
    {
        public override System.ComponentModel.TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            return new StandardValuesCollection(new string[] {"ZPLSendPrinter",
                                                 "PDFPrinter",
                                                 "PDF"});

        }
        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            //true means show a combobox
            return true;
        }

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }
    }
}
