using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Globalization;
using log4net;
using System.Windows.Interop;
using System.IO;
using System.Xml;
using System.Diagnostics;
using System.Windows.Threading;
using System.Threading;

namespace MecaSim.UserControls
{

    /// <summary>
    /// 
    /// </summary>
    public partial class ucLogReader : UserControl
    {
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        CollectionViewSource cvs;
        ObservableCollection<Classes.clLogEntry> Logs = new ObservableCollection<Classes.clLogEntry>();

        private List<string> lsThreads = new List<string>();
        private List<string> lsLevels = new List<string>();
        private string sBuffer = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        public ucLogReader()
        {
            InitializeComponent();

            //initialisation de la collextionviewsource
            cvs = (CollectionViewSource)(this.Resources["LogFileCollectionViewSource"]);
            //Mise à jour de la collectionViewSource
            sBuffer = string.Format("<root>{0}</root>", ReadFile(GlobalFunctions.PATHLOG + GlobalFunctions.LOG));
            UpdateEntries();
        }

        /// <summary>
        /// Ouvre le fichier Log et renvoi le buffer
        /// </summary>
        public string ReadFile(string fileName)
        {
            string sBufferTmp = string.Empty;
            try
            {
                //Ouverture du fichier et lecture du contenu
                FileStream oFileStream = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Read, FileShare.ReadWrite);
                StreamReader oStreamReader = new StreamReader(oFileStream);
                sBufferTmp = oStreamReader.ReadToEnd();
                oStreamReader.Close();
                oFileStream.Close();
            }
            catch (Exception ex)
            {
                //Initialisation du contenu
                Logs.Clear();
                sBufferTmp = string.Empty;
                try
                {
                    //Ouverture du fichier et lecture du contenu
                    FileStream oFileStream = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);
                    oFileStream.SetLength(0);
                    oFileStream.Close();
                }
                catch (Exception ex2)
                {
                    sBufferTmp = string.Empty;
                }
            }
            return sBufferTmp;
        }

        /// <summary>
        /// Met à jour de la source de la CollectionViewSource pour fichier log
        /// </summary>
        public void UpdateEntries()
        {
            //Initialisation du contenu
            Logs.Clear();
            DateTime dt = new DateTime(1970, 1, 1, 0, 0, 0, 0);
            string sXml = string.Empty;
            int iIndex = 1;

            try
            {
                //Lecture de chaque tag d'un log4net event
                #region Read File Buffer

                StringReader oStringReader = new StringReader(sBuffer);
                XmlTextReader oXmlTextReader = new XmlTextReader(oStringReader);
                oXmlTextReader.Namespaces = false;
                while (oXmlTextReader.Read())
                {
                    if ((oXmlTextReader.NodeType == XmlNodeType.Element) && (oXmlTextReader.Name == "log4j:event"))
                    {
                        Classes.clLogEntry logentry = new Classes.clLogEntry();

                        logentry.Item = iIndex;

                        //Conversion pour date et heure
                        double dSeconds = Convert.ToDouble(oXmlTextReader.GetAttribute("timestamp"));
                        logentry.TimeStamp = dt.AddMilliseconds(dSeconds).ToLocalTime();
                        logentry.Time = string.Format("{0} {1}", logentry.TimeStamp.ToShortDateString(), logentry.TimeStamp.ToString("hh:mm:ss.fff tt"));
                        logentry.Thread = oXmlTextReader.GetAttribute("thread");
                        logentry.Level = oXmlTextReader.GetAttribute("level");

                        //Lecture du fichier XML
                        #region read xml

                        while (oXmlTextReader.Read())
                        {
                            if (oXmlTextReader.Name == "log4j:event")   // end element
                                break;
                            else
                            {
                                switch (oXmlTextReader.Name)
                                {
                                    case ("log4j:message"):
                                        {
                                            logentry.Message = oXmlTextReader.ReadString();
                                            break;
                                        }
                                    case ("log4j:data"):
                                        {
                                            switch (oXmlTextReader.GetAttribute("name"))
                                            {
                                                case ("log4jmachinename"):
                                                    {
                                                        logentry.MachineName = oXmlTextReader.GetAttribute("value");
                                                        break;
                                                    }
                                                case ("log4net:HostName"):
                                                    {
                                                        logentry.HostName = oXmlTextReader.GetAttribute("value");
                                                        break;
                                                    }
                                                case ("log4net:UserName"):
                                                    {
                                                        logentry.UserName = oXmlTextReader.GetAttribute("value");
                                                        break;
                                                    }
                                                case ("log4japp"):
                                                    {
                                                        logentry.App = oXmlTextReader.GetAttribute("value");
                                                        break;
                                                    }
                                            }
                                            break;
                                        }
                                    case ("log4j:throwable"):
                                        {
                                            logentry.Throwable = oXmlTextReader.ReadString();
                                            break;
                                        }
                                    case ("log4j:locationInfo"):
                                        {
                                            logentry.Class = oXmlTextReader.GetAttribute("class");
                                            logentry.Method = oXmlTextReader.GetAttribute("method");
                                            logentry.File = oXmlTextReader.GetAttribute("file");
                                            logentry.Line = oXmlTextReader.GetAttribute("line");
                                            break;
                                        }
                                }
                            }
                        }

                        #endregion

                        //Ajout du log4net event au contenu wpf pour affichage dans listview
                        Logs.Add(logentry);
                        iIndex++;
                    }
                }
                #endregion

                //Mise à jour de la source de la CollectionViewSource
                cvs.Source = Logs;

                //Met à jour la liste des numéro de thread
                List<string> lsTmpThreads = new List<string>();
                List<string> lsTmpLevels = new List<string>();


                //Suppression des checkbox pour threads
                spThreads.Children.Clear();
                //Suppression des checkbox pour levels
                spLevels.Children.Clear();
                //Efface les élements existants
                lsThreads.Clear();
                lsLevels.Clear();

                //Recherche des numéro de thread dans la class Entries
                if (Logs.Count != 0)
                {
                    for (var iCpt = 0; iCpt < Logs.Count; iCpt++)
                    {
                        //Test si numéro de thread existe dans la liste
                        bool ifExists = lsTmpThreads.Any(Logs[iCpt].Thread.Equals);
                        if (ifExists == false)
                        {
                            //Si non existant, ajoute le thread dans la liste
                            lsTmpThreads.Add(Logs[iCpt].Thread);
                        }

                        //Test si nom level existe dans la liste
                        ifExists = lsTmpLevels.Any(Logs[iCpt].Level.Equals);
                        if (ifExists == false)
                        {
                            //Si non existant, ajoute le thread dans la liste
                            lsTmpLevels.Add(Logs[iCpt].Level);
                        }
                    }
                }
                //Classement des Threads et Levels
                lsTmpThreads.Sort();
                lsTmpLevels.Sort();

                //Création des checkbox pour thread
                foreach (var item in lsTmpThreads)
                {
                    //Ajout d'une CheckBox
                    CheckBox myCheckBox = new CheckBox();
                    //myCheckBox.Name = "cb" + item;
                    myCheckBox.Content = item;
                    myCheckBox.IsChecked = true;
                    myCheckBox.Click += cbThread_Click;
                    spThreads.Children.Add(myCheckBox);
                }

                //Création des checkbox pour levels
                foreach (var item in lsTmpLevels)
                {
                    //Ajout d'une CheckBox
                    CheckBox myCheckBox = new CheckBox();
                    //myCheckBox.Name = "cb" + item;
                    myCheckBox.Content = item;
                    myCheckBox.IsChecked = true;
                    myCheckBox.Click += cbLevels_Click;
                    spLevels.Children.Add(myCheckBox);
                }

            }
            catch (Exception ex)
            {
                //Initialisation du contenu
                Logs.Clear();
            }
        }

        /// <summary>
        /// Filtre le(s) numéro(s) de Level(s) décoché(s)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Level_Filter(object sender, FilterEventArgs e)
        {
            Classes.clLogEntry item = e.Item as Classes.clLogEntry;
            // Set e.Accepted to false to remove the item in the list
            foreach (var itemLevel in lsLevels)
            {
                if (item == null || item.Level == itemLevel)
                {
                    e.Accepted = false;
                }
            }
        }

        /// <summary>
        /// Filtre le(s) numéro(s) de thread(s) décoché(s)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Thread_Filter(object sender, FilterEventArgs e)
        {
            Classes.clLogEntry item = e.Item as Classes.clLogEntry;
            // Set e.Accepted to false to remove the item in the list
            foreach (var itemThread in lsThreads)
            {
                if (item == null || item.Thread == itemThread)
                {
                    e.Accepted = false;
                }
            }
        }

        /// <summary>
        /// Récupère le(s) checkbox thread(s) décochée(s)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbThread_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cbTemp = new CheckBox();
            cbTemp = (CheckBox)sender;


            if (cbTemp.IsChecked.Value)
            {
                //Si chekbox cochée, retrait du filtre correspondant
                if (lsThreads.Count > 0)
                {
                    //Retrait du numéro de thread a filtrer
                    lsThreads.Remove(cbTemp.Content.ToString());
                }
                cvs.Filter -= new FilterEventHandler(Thread_Filter);
            }
            else
            {
                //Si checkBox décochée, ajout du numéro de thread pour filtre
                lsThreads.Add(cbTemp.Content.ToString());
                cvs.Filter += new FilterEventHandler(Thread_Filter);
            }
        }

        /// <summary>
        /// Récupère le(s) checkbox level(s) décochée(s)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbLevels_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cbTemp = new CheckBox();
            cbTemp = (CheckBox)sender;

            if (cbTemp.IsChecked.Value)
            {
                //Si chekbox cochée, retrait du filtre correspondant
                if (lsLevels.Count > 0)
                {
                    //Retrait du numéro de thread a filtrer
                    lsLevels.Remove(cbTemp.Content.ToString());
                }
                cvs.Filter -= new FilterEventHandler(Level_Filter);
            }
            else
            {
                //Si checkBox décochée, ajout du numéro de thread pour filtre
                lsLevels.Add(cbTemp.Content.ToString());
                cvs.Filter += new FilterEventHandler(Level_Filter);
            }
        }

        /// <summary>
        /// Met à jour le contenu de la liste sur appuie du bouton
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRefreshLog_Click(object sender, RoutedEventArgs e)
        {
            Stopwatch st = new Stopwatch();
            st.Reset();
            st.Start();

            sBuffer = string.Format("<root>{0}</root>", ReadFile(GlobalFunctions.PATHLOG + GlobalFunctions.LOG));
            UpdateEntries();
            st.Stop();
            long elaps = st.ElapsedMilliseconds;
            this.Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(() =>
            {
                ReadLogTime.Content = "Reading Log Time : " + elaps.ToString() + " ms";
            }));
        }

        private void btnDeleteLog_Click(object sender, RoutedEventArgs e)
        {
            //Initialisation du contenu
            Logs.Clear();
            //string FileName = @"LogRobot.xml";
            string FileName = GlobalFunctions.PATHLOG + GlobalFunctions.LOG;

            try
            {
                //Ouverture du fichier et lecture du contenu
                FileStream oFileStream = new FileStream(FileName, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);
                oFileStream.SetLength(0);
                oFileStream.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            sBuffer = string.Empty;
            UpdateEntries();
        }
        /// <summary>
        /// Evite la sélection
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbLevels_LostFocus(object sender, RoutedEventArgs e)
        {
            cbLevels.SelectedIndex = -1;
        }

        /// <summary>
        /// Evite la sélection
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbThreads_LostFocus(object sender, RoutedEventArgs e)
        {
            cbThreads.SelectedIndex = -1;
        }

    }

    /// <summary>
    /// Pour CollectionViewSource
    /// </summary>
    public class Entries : ObservableCollection<Classes.clLogEntry>
    {

        /// <summary>
        /// 
        /// </summary>
        public Entries()
        {
        }
    }

}
