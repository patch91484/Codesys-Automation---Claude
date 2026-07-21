using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Codesys_Automation.User_Controls;
using System.Diagnostics;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Reflection;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;
using System.Threading.Tasks;


// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace Codesys_Automation
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }



        private async void NavigationViewControl_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.IsSettingsSelected) return;

            var selectedItem = (NavigationViewItem)args.SelectedItem;
            string pageTag = (string)selectedItem.Tag;

            switch (pageTag)
            {
                case "MainLayoutPage":
                    MainLayoutPage.Visibility = Visibility.Visible;
                    GVLPage.Visibility = Visibility.Collapsed;
                    IOMappingPage.Visibility = Visibility.Collapsed;
                    EquipmentPage.Visibility = Visibility.Collapsed;
                    CommodityPage.Visibility = Visibility.Collapsed;
                    AerationPage.Visibility = Visibility.Collapsed;
                    GatesPage.Visibility = Visibility.Collapsed;
                    PathsPage.Visibility = Visibility.Collapsed;
                    break;
                case "GVLPage":
                    MainLayoutPage.Visibility = Visibility.Collapsed;
                    GVLPage.Visibility = Visibility.Visible;
                    IOMappingPage.Visibility = Visibility.Collapsed;
                    EquipmentPage.Visibility = Visibility.Collapsed;
                    CommodityPage.Visibility = Visibility.Collapsed;
                    AerationPage.Visibility = Visibility.Collapsed;
                    GatesPage.Visibility = Visibility.Collapsed;
                    PathsPage.Visibility = Visibility.Collapsed;
                    PathsPage.Visibility = Visibility.Collapsed;
                    GVLPage.Refresh();
                    break;
                case "IOMappingPage":
                    MainLayoutPage.Visibility = Visibility.Collapsed;
                    GVLPage.Visibility = Visibility.Collapsed;
                    IOMappingPage.Visibility = Visibility.Visible;
                    EquipmentPage.Visibility = Visibility.Collapsed;
                    CommodityPage.Visibility = Visibility.Collapsed;
                    AerationPage.Visibility = Visibility.Collapsed;
                    GatesPage.Visibility = Visibility.Collapsed;
                    PathsPage.Visibility = Visibility.Collapsed;
                    IOMappingPage.Refresh();
                    break;
                case "EquipmentPage":
                    MainLayoutPage.Visibility = Visibility.Collapsed;
                    GVLPage.Visibility = Visibility.Collapsed;
                    IOMappingPage.Visibility = Visibility.Collapsed;
                    EquipmentPage.Visibility = Visibility.Visible;
                    CommodityPage.Visibility = Visibility.Collapsed;
                    AerationPage.Visibility = Visibility.Collapsed;
                    GatesPage.Visibility = Visibility.Collapsed;
                    PathsPage.Visibility = Visibility.Collapsed;
                    EquipmentPage.Refresh();
                    break;
                case "CommodityPage":
                    MainLayoutPage.Visibility = Visibility.Collapsed;
                    GVLPage.Visibility = Visibility.Collapsed;
                    IOMappingPage.Visibility = Visibility.Collapsed;
                    EquipmentPage.Visibility = Visibility.Collapsed;
                    CommodityPage.Visibility = Visibility.Visible;
                    AerationPage.Visibility = Visibility.Collapsed;
                    GatesPage.Visibility = Visibility.Collapsed;
                    PathsPage.Visibility = Visibility.Collapsed;
                    CommodityPage.Refresh();
                    break;
                case "GatesPage":
                    MainLayoutPage.Visibility = Visibility.Collapsed;
                    GVLPage.Visibility = Visibility.Collapsed;
                    IOMappingPage.Visibility = Visibility.Collapsed;
                    EquipmentPage.Visibility = Visibility.Collapsed;
                    CommodityPage.Visibility = Visibility.Collapsed;
                    AerationPage.Visibility = Visibility.Collapsed;
                    GatesPage.Visibility = Visibility.Visible;
                    PathsPage.Visibility = Visibility.Collapsed;
                    GatesPage.Refresh();
                    break;
                case "AerationPage":
                    MainLayoutPage.Visibility = Visibility.Collapsed;
                    GVLPage.Visibility = Visibility.Collapsed;
                    IOMappingPage.Visibility = Visibility.Collapsed;
                    EquipmentPage.Visibility = Visibility.Collapsed;
                    CommodityPage.Visibility = Visibility.Collapsed;
                    AerationPage.Visibility = Visibility.Visible;
                    GatesPage.Visibility = Visibility.Collapsed;
                    PathsPage.Visibility = Visibility.Collapsed;
                    AerationPage.Refresh();
                    break;
                case "PathsPage":
                    MainLayoutPage.Visibility = Visibility.Collapsed;
                    GVLPage.Visibility = Visibility.Collapsed;
                    IOMappingPage.Visibility = Visibility.Collapsed;
                    EquipmentPage.Visibility = Visibility.Collapsed;
                    CommodityPage.Visibility = Visibility.Collapsed;
                    AerationPage.Visibility = Visibility.Collapsed;
                    GatesPage.Visibility = Visibility.Collapsed;
                    PathsPage.Visibility = Visibility.Visible;
                    PathsPage.Refresh();
                    break;
                case "SaveState":
                    await SaveState();
                    break;
                case "OpenState":
                    await OpenState();
                    MainLayoutPage.ReDrawAllPaths();
                    break;
            }
        }

        private string jsonString;

        private async Task SaveState()
        {
            List<SerializableParentControl> serializableParentControls = new List<SerializableParentControl>();

            foreach (var element in MainLayoutPage.canvas.Children)
            {
                if (element is ParentControl parent)
                {
                   SerializableParentControl serializableParentControl = ConvertParentToSerial(parent);
                   serializableParentControls.Add(serializableParentControl);
                }
            }

            ProjectState projectState = new ProjectState
            {
                Settings = MainLayoutPage.GetSettings(),
                Controls = serializableParentControls
            };

            jsonString = JsonSerializer.Serialize(projectState);

            await SaveJsonStringToFile(jsonString);
        }

        private async Task OpenState()
        {
            string jsonString = await LoadJsonStringFromFile();
            if (jsonString != null)
            {
                List<SerializableParentControl> serializableParentControls;
                ProjectSettings settings = null;

                // Legacy files (saved before ProjectSettings existed) are a bare JSON
                // array of controls with no wrapping object at all. Check the root
                // element's shape before deciding how to deserialize, rather than
                // guessing from a version number that was never there to begin with.
                using (JsonDocument doc = JsonDocument.Parse(jsonString))
                {
                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        serializableParentControls = JsonSerializer.Deserialize<List<SerializableParentControl>>(jsonString);
                    }
                    else
                    {
                        ProjectState projectState = JsonSerializer.Deserialize<ProjectState>(jsonString);
                        serializableParentControls = projectState.Controls ?? new List<SerializableParentControl>();
                        settings = projectState.Settings;
                    }
                }

                // Legacy files have no settings to restore - MainLayoutPage simply keeps
                // whatever it already started up with (empty prefixes, 1.01 counters).
                if (settings != null)
                {
                    MainLayoutPage.ApplySettings(settings);
                }

                foreach (SerializableParentControl serializableParentControl in serializableParentControls)
                {
                    ParentControl parent = ConvertSerialToParent(serializableParentControl);
                    MainLayoutPage.canvas.Children.Add(parent);
                    Canvas.SetZIndex(parent, 1);

                }
            }
            MainLayoutPage.canvas.UpdateLayout();
        }


        private SerializableParentControl ConvertParentToSerial(ParentControl parent)
        {
            SerializableParentControl parentControl = new SerializableParentControl
            {
                FlowsTo = parent.FlowsTo,
                Id = parent.Id,
                ParentType = parent.customControl.GetType().ToString(),
                TagName = parent.TagName,
                Comment = parent.comment,
                CanvasLeft = Canvas.GetLeft(parent),
                CanvasTop = Canvas.GetTop(parent),
                Addresses = GetPropertyNamesAndValues(parent.customControl),
            };
            return parentControl;
        }

        private ParentControl ConvertSerialToParent(SerializableParentControl serializableParentControl)
        {
            // You might need to adjust the constructor or properties for ParentControl based on your actual implementation
            ParentControl parentControl = new ParentControl
            {
                FlowsTo = serializableParentControl.FlowsTo,
                Id = serializableParentControl.Id,
                TagName = serializableParentControl.TagName,
                comment = serializableParentControl.Comment
            };

            // Set Canvas.Left and Canvas.Top
            Canvas.SetLeft(parentControl, serializableParentControl.CanvasLeft);
            Canvas.SetTop(parentControl, serializableParentControl.CanvasTop);

            // Recreate the customControl object from its type and properties
            Type customControlType = Type.GetType(serializableParentControl.ParentType);
            object customControl = Activator.CreateInstance(customControlType);
            SetPropertyValues(customControl, serializableParentControl.Addresses);
            parentControl.customControl = (ICustomControl)customControl; // Replace CustomControlBase with the base class or interface for your custom controls

            return parentControl;
        }

        public List<Tuple<string, object>> GetPropertyNamesAndValues(object obj)
        {
            List<Tuple<string, object>> propertiesAndValues = new List<Tuple<string, object>>();

            if (obj == null)
            {
                return propertiesAndValues;
            }

            Type objType = obj.GetType();
            PropertyInfo[] properties = objType.GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (property.PropertyType == typeof(string))
                {
                    string propertyName = property.Name;
                    object propertyValue = property.GetValue(obj);

                    propertiesAndValues.Add(new Tuple<string, object>(propertyName, propertyValue));
                }
                else if (property.PropertyType == typeof(int))
                {
                    string propertyName = property.Name;
                    object propertyValue = property.GetValue(obj);

                    propertiesAndValues.Add(new Tuple<string, object>(propertyName, propertyValue));
                }
            }

            return propertiesAndValues;
        }

        private async Task SaveJsonStringToFile(string jsonString)
        {
            FileSavePicker savePicker = new FileSavePicker
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary
            };
            savePicker.FileTypeChoices.Add("JSON", new List<string> { ".json" });

            StorageFile file = await savePicker.PickSaveFileAsync();
            if (file != null)
            {
                await FileIO.WriteTextAsync(file, jsonString);
            }
        }

        private async Task<string> LoadJsonStringFromFile()
        {
            FileOpenPicker openPicker = new FileOpenPicker
            {
                ViewMode = PickerViewMode.List,
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary
            };
            openPicker.FileTypeFilter.Add(".json");

            StorageFile file = await openPicker.PickSingleFileAsync();
            if (file != null)
            {
                return await FileIO.ReadTextAsync(file);
            }
            return null;
        }

        private void SetPropertyValues(object obj, List<Tuple<string, object>> propertiesAndValues)
        {
            Type objType = obj.GetType();

            foreach (Tuple<string, object> propertyAndValue in propertiesAndValues)
            {
                PropertyInfo property = objType.GetProperty(propertyAndValue.Item1);
                if (property != null && property.CanWrite)
                {
                    if (property.PropertyType.Name == "String" && propertyAndValue.Item2 is JsonElement element)
                    {
                        property.SetValue(obj, element.GetString());
                    }
                    else if (property.PropertyType.Name == "Int32" && propertyAndValue.Item2 is JsonElement element2)
                    {
                        property.SetValue(obj, element2.GetInt32());
                    }
                    else
                    {
                        property.SetValue(obj, propertyAndValue.Item2);
                    }
                }
            }
        }

    }
}

