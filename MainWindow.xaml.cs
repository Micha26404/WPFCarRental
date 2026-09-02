//using Microsoft.Win32;
//using System;
using System.Collections;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
//using System.IO;
//using System.Linq;
//using System.Reflection;
//using System.Runtime.CompilerServices;
//using System.Runtime.Remoting.Messaging;
//using System.Security.Policy;
//using System.Text;
using System.Text.RegularExpressions;
//using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
//using System.Windows.Controls.Primitives;
//using System.Windows.Data;
//using System.Windows.Documents;
using System.Windows.Input;
//using System.Windows.Interop;
using System.Windows.Media;
using System.Xml.Linq;
//using System.Windows.Media.Imaging;
//using System.Windows.Navigation;
//using System.Windows.Shapes;
//using System.Windows.Threading;
//using Xceed.Wpf.AvalonDock.Controls;
//using static System.Net.Mime.MediaTypeNames;
using xctk = Xceed.Wpf.Toolkit;
//using System.Runtime.Remoting.Channels;
namespace WPF
{
    public partial class MainWindow : Window
    {
        //string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"E:\\university\\Car rental software\\Database.mdf\";Integrated Security=True;Info=True;User ID=sql;Password=sql;Connect Timeout=30";
        string connectionstring = Car_rental_software.Properties.Settings.Default.con;
        public class Car {
            public string brand { get; set; }
            public string model { get; set; }
            public string body_type, fuel_type, registration;
            public string image_path {get; set;}
            public decimal engine, rent_price;
            public int id { get; set; } public int mileage, year, power;
            Car() { }
            public Car(int _id, string _brand, string _model, int _year, string _body_type, string _fuel_type,
                decimal _engine, int _power, int _mileage, string _registration, decimal _rent_price, string _image_path) {
                id = _id;
                brand = _brand;
                model = _model;
                body_type = _body_type;
                fuel_type = _fuel_type;
                year = _year;
                power = _power;
                engine = _engine; 
                mileage = _mileage;
                rent_price = _rent_price;
                registration = _registration;
                image_path = _image_path;
            }
        }
        public class Body_type {
            public string name { get; set; }
            public int id { get; set; }
            public Body_type(int _id, string _name) {
                id = _id;
                name = _name;
            }
        }
        public class Fuel_type {
            public string name { get; set; }
            public int id { get; set; }
            public Fuel_type(int _id, string _name) {
                id = _id;
                name = _name;
            }
        }
        void log(string log) {
            string text = "\n\t" + DateTime.Now.ToString() + " " + log;
            messages.Text += text;
        }
        void exception(Exception ex) {
            messagebar.Text = ex.Message;
            string text = "\n\t!!!" + DateTime.Now.ToString() + " " + ex.Message;
            messages.Text += text;
        }
        void message(string msg)
        {
            messagebar.Text = msg;
            string text = "\n\t" + DateTime.Now.ToString() + " " + msg;
            messages.Text += text;
        }
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //load data to datatables which are sources for datagrids
            CarsGridRefresh(null, null);
            ClientsGridRefresh(null, null);
            OrdersGridRefresh(null, null);
            //Fill form comboboxes
            //CarsComboboxRefresh();
            ClientsComboboxRefresh();

            //Attributes Panel Comboboxes
            AttributesComboboxesRefresh();

            ClientsCatalog.ItemsSource = clients_dt.DefaultView;
            ClientsCatalog.AutoGenerateColumns = true;
            ClientsCatalog.CanUserAddRows = false;
            ClientsCatalog.CanUserDeleteRows = false;

            OrdersCatalog.ItemsSource = orders_dt.DefaultView;
            OrdersCatalog.AutoGenerateColumns = true;
            OrdersCatalog.CanUserAddRows = false;
            OrdersCatalog.CanUserDeleteRows = false;

            //disable order return date
            OrderFormReturnDate.IsEnabled = false;

            //CarClearForm();
            ClientClearForm();
            OrderClearForm();
        }
        //DataTable cars_dt = new DataTable();
        DataTable clients_dt = new DataTable();
        DataTable orders_dt = new DataTable();
        //Grid Refreshes
        public void CarsGridRefresh(object sender, EventArgs e)
        {
            //clear and fill image_paths list
            //cars.Clear();
            //query to fill list
            //string query = "Select image_path from cars";
            CarGallery.ItemsSource = null;
            string query =
                "select cars.id, cars.brand, cars.model, body_types.name as body_type, cars.year, " +
                "fuel_types.name as fuel_type, cars.engine, cars.power, cars.mileage, " +
                "cars.rent_price,cars.registration, cars.image_path " +
                "from cars " +
                "join fuel_types on fuel_types.id=cars.fuel_type_id " +
                "join body_types on body_types.id=cars.body_type_id";
            log("car grid refresh");
            try
            {
                //getquery(clients_dt, query);
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //log(reader.GetValue(0).ToString());
                                int carid = reader.GetInt32(0);

                                //log(reader.GetValue(1).ToString());
                                string carbrand = reader.GetString(1);

                                //log(reader.GetValue(2).ToString());
                                string carmodel = reader.GetString(2);

                                //log(reader.GetValue(3).ToString());
                                string carbodytype = reader.GetString(3);

                                //log(reader.GetValue(4).ToString());
                                int caryear = reader.GetInt32(4);

                                //log(reader.GetValue(5).ToString());
                                string carfueltype = reader.GetString(5);

                                //log(reader.GetValue(6).ToString());
                                decimal carengine = reader.GetDecimal(6);

                                //log(reader.GetValue(7).ToString());
                                int carpower = reader.GetInt32(7);

                                //log(reader.GetValue(8).ToString());
                                int carmileage = reader.GetInt32(8);

                                //log(reader.GetValue(9).ToString());
                                decimal carrentprice = reader.GetDecimal(9);

                                //log(reader.GetValue(10).ToString());
                                string carregistration = reader.GetString(10);

                                //log(reader.GetValue(11).ToString());
                                string carimagepath = reader.GetString(11);

                                Car car = new Car(carid, carbrand, carmodel, caryear, carbodytype, carfueltype,
                                    carengine, carpower, carmileage, carregistration, carrentprice, carimagepath);
                                //cars.Add(car);
                                //CarGallery.ItemsSource = cars;
                                //foreach (Car c in cars) {
                                    CarGallery.Items.Add(car);
                                log(car.fuel_type);
                                //    }
                            }
                        }
                    }
                }
                //log("cars count: " + cars.Count());
            }
            catch (Exception ex)
            {
                //Error.Text = ex.Message;
                exception(ex);
            }
        }
        void GetCarInfo(object sender, EventArgs e) {
            var car = CarGallery.SelectedItem as Car;
            if (car is not null && CarInfo.Text.Split(" ")[0] != car.id.ToString()) {//only on different item selected
                CarInfo.Text = "";
                //CarInfo.Text += car.id;
                CarInfo.Text += "brand:\t\t"+car.brand+"\n";
                CarInfo.Text += "model:\t\t"+car.model+"\n";
                CarInfo.Text += "brand:\t\t"+car.brand+"\n";
                CarInfo.Text += "body type:\t"+car.body_type+"\n";
                CarInfo.Text += "fuel type:\t"+car.fuel_type+"\n";
                CarInfo.Text += "year:\t\t"+car.year+"\n";
                CarInfo.Text += "engine:\t\t"+((float)car.engine)+" litre\n";
                CarInfo.Text += "power:\t\t"+car.power+"\n";
                CarInfo.Text += "mileage:\t\t"+car.mileage+"\n";
                CarInfo.Text += "rent price:\t"+((float)car.rent_price)+"\n";
                CarInfo.Text += "registration:\t"+car.registration;
            }
        }
        public void ClientsGridRefresh(object sender, EventArgs e)
        {
            log("clients grid refresh");
            string query = "Select " +
                "id as ID," +
                "last_name as 'Last name', first_name as 'First name', phone as Phone, email as Email from clients";

            //Get list of filters and append to query with ANDs inbetween
            var Filters = new ArrayList();

            //Filter by Last Name 
            if (!FilterClientLastNameString.Text.Equals(""))
            { Filters.Add(" clients.last_name LIKE \'%" + FilterClientLastNameString.Text + "%\'"); }

            //Filter by First Name 
            if (!FilterClientFirstNameString.Text.Equals(""))
            { Filters.Add(" clients.first_name LIKE \'%" + FilterClientFirstNameString.Text + "%\'"); }

            //Filter by Phone 
            if (!FilterClientPhoneString.Text.Equals(""))
            { Filters.Add(" clients.phone LIKE \'%" + FilterClientPhoneString.Text + "%\'"); }

            //Filter by Email 
            if (!FilterClientEmailString.Text.Equals(""))
            { Filters.Add(" clients.email LIKE \'%" + FilterClientEmailString.Text + "%\'"); }

            //If filtering enabled add filters to query
            if (Filters.Count > 0)
            {
                query += " WHERE ";

                if (Filters.Count > 1)
                    for (int i = 0; i < Filters.Count; i++)
                    {
                        query += Filters[i];
                        if (i < Filters.Count - 1) { query += " AND "; }
                    }
                else { query += Filters[0]; }
            }

            //query
            try
            {
                getquery(clients_dt, query);
            }
            catch (Exception ex)
            {
                //Error.Text = ex.Message;
                exception(ex);
            }
        }
        public void OrdersGridRefresh(object sender, EventArgs e)
        {
            log("orders grid refresh");
            string query = "Select " +
                "orders.id as ID," +
                "CONCAT(clients.last_name,' ',clients.first_name,' ',clients.id) as Client," +
                "CONCAT(cars.brand,' ',cars.model,' ',cars.registration,' ',Cars.id) as Car, cars.year as Year, " +
                "CASE WHEN orders.rent_date IS NOT NULL THEN FORMAT(orders.rent_date,'dd-MM-yyyy') END AS 'Rent date', " +
                "CASE WHEN orders.due_date IS NOT NULL THEN FORMAT(orders.due_date,'dd-MM-yyyy') END AS 'Due date', " +
                "CASE WHEN orders.return_date IS NOT NULL THEN FORMAT(orders.return_date,'dd-MM-yyyy') END AS 'Return date'," +
                "CASE WHEN orders.return_date IS NULL THEN datediff(day,orders.due_date,GETDATE())" +
                      "WHEN orders.return_date IS NOT NULL THEN datediff(day,orders.rent_date,due_date)" +
                      " END AS 'Days' " +
                "from orders " +
                "join cars on cars.id=orders.car_id " +
                "join clients on clients.id=orders.client_id";

            //Get list of filters and append to query with ANDs inbetween
            var Filters = new ArrayList();

            //Filter by Last Name 
            if (!string.IsNullOrWhiteSpace(FilterOrderClientString.Text))
            { Filters.Add(" clients.last_name LIKE \'%" + FilterOrderClientString.Text + "%\'"); }

            //Filter by Car 
            //if (!string.IsNullOrWhiteSpace(FilterOrderCarString.Text))
            //{ Filters.Add(" Cars.name LIKE \'%" + FilterOrderCarString.Text + "%\'"); }

            //Filter by Year 
            if (!string.IsNullOrWhiteSpace(FilterOrderYearString.Text))
            { Filters.Add(" Cars.year LIKE \'%" + FilterOrderYearString.Text + "%\'"); }


            //dates
            string date;

            //Filter by Rent Date
            date = FilterOrderRentDateString.Text;
            if (!string.IsNullOrWhiteSpace(date))
            { Filters.Add(" orders.rent_date >= CONVERT(datetime,\'" + date + "\',105)"); }

            //Filter by Due Date
            date = FilterOrderDueDateString.Text;
            if (!string.IsNullOrWhiteSpace(date))
            { Filters.Add(" orders.due_date <= CONVERT(datetime,\'" + date + "\',105)"); }

            //Filter by Return Date
            date = FilterOrderReturnDateString.Text;
            if (!string.IsNullOrWhiteSpace(date))
            { Filters.Add(" orders.return_date <= CONVERT(datetime,\'" + date + "\',105)"); }

            //If filtering enabled add filters to query
            if (Filters.Count > 0)
            {
                query += " WHERE ";

                if (Filters.Count > 1)
                    for (int i = 0; i < Filters.Count; i++)
                    {
                        query += Filters[i];
                        if (i < Filters.Count - 1) { query += " AND "; }
                    }
                else { query += Filters[0]; }
            }

            //query
            try
            {
                getquery(orders_dt, query);
            }
            catch (Exception ex)
            {
                //Error.Text = ex.Message;
                exception(ex);
            }
        }
        public void ClientsComboboxRefresh()
        {
            ComboboxRefresh(OrderFormClientLNFNID, "select last_name,first_name,id from clients");
        }
        public void AttributesComboboxesRefresh()
        {
            ComboboxRefresh(SelectBodyTypeIDN, "select name, id from body_types");
            ComboboxRefresh(SelectFuelTypeIDN, "select name, id from fuel_types");
        }
        //Queries
        private void QueryExecuteButton_Click(object sender, RoutedEventArgs e)
        {
            SQLquery();
        }//sql panel submit button
        public void setquery(string sql)
        {
            try
            {
                SqlConnection con = new SqlConnection(connectionstring);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlCommand NewCmd = con.CreateCommand();
                NewCmd.Connection = con;
                NewCmd.CommandType = CommandType.Text;
                NewCmd.CommandText = sql;
                
                int affected = NewCmd.ExecuteNonQuery();//number of rows affected
                con.Close();
                
                message("rows affected: " + affected);
                log(sql);
            }
            catch (Exception ex)
            {
                //Not affected
                //MessageBox.Show("no rows affected:\n" + ex.ToString());
                message("no rows affected:\n" + ex.ToString());
            }
        }   //nonquery with error feedback - used only in sql tab
        public void SQLquery()//selects between set and get query
        {
            if (SQLqueryString.Text != string.Empty)
            {
                if (SQLqueryString.Text.Contains("Select"))
                {
                    setquery(SQLqueryString.Text);
                }
                else getquery(SQLgrid, SQLqueryString.Text);
            }
        }//for sql panel; select getquery or setquery based on select existence
        public void getquery(DataTable dt, string query)
        {
            try
            {
                dt.Clear();

                //string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"E:\\university\\Car rental software\\Database.mdf\";Integrated Security=True";
                //string strConnection = Properties.Settings.Default.WPF_DBConnectionString;
                SqlConnection con = new SqlConnection(connectionstring);

                SqlCommand sqlCmd = new SqlCommand();
                sqlCmd.Connection = con;
                sqlCmd.CommandType = CommandType.Text;
                sqlCmd.CommandText = query;
                SqlDataAdapter sqlDataAdap = new SqlDataAdapter(sqlCmd);

                sqlDataAdap.Fill(dt);
                con.Close();
                //log(query);
            }
            catch (Exception ex)
            {
                //Error.Text=ex.Message;
                exception(ex);
            }
        }//refresh datatable to refresh grid items
        public void getquery(DataGrid grid, string query)
        {
            try
            {
                SqlConnection con = new SqlConnection(connectionstring);

                SqlCommand sqlCmd = new SqlCommand();
                sqlCmd.Connection = con;
                sqlCmd.CommandType = CommandType.Text;
                sqlCmd.CommandText = query;
                SqlDataAdapter sqlDataAdap = new SqlDataAdapter(sqlCmd);

                DataTable dtRecord = new DataTable();
                sqlDataAdap.Fill(dtRecord);
                con.Close();
                grid.ItemsSource = null;
                grid.ItemsSource = dtRecord.DefaultView;
                //log(query);
            }
            catch (Exception ex)
            {
                //Error.Text=ex.Message; 
                exception (ex);
            }
        }//query to grid used in sql panel
        public string getquery(string query)
        {
            try
            {
                SqlConnection con = new SqlConnection(connectionstring);

                SqlCommand sqlCmd = new SqlCommand();
                sqlCmd.Connection = con;
                sqlCmd.CommandType = CommandType.Text;
                sqlCmd.CommandText = query;
                SqlDataAdapter sqlDataAdap = new SqlDataAdapter(sqlCmd);

                DataTable dtRecord = new DataTable();

                sqlDataAdap.Fill(dtRecord);
                con.Close();
                return dtRecord.Rows[0][0].ToString();
                //log(query);
            }
            catch (Exception ex)
            {
                //Error.Text=ex.Message;
                exception(ex);
                return null;
            }
        }//old query for single row to string
        public void ComboboxRefresh(ComboBox combo, string query)
        {
            combo.Items.Clear();

            string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"E:\\university\\Car rental software\\Database.mdf\";Integrated Security=True";
            //string strConnection = Properties.Settings.Default.WPF_DBConnectionString;
            SqlConnection con = new SqlConnection(connectionstring);

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.Connection = con;
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = query;
            SqlDataAdapter sqlDataAdap = new SqlDataAdapter(sqlCmd);

            DataTable dtRecord = new DataTable();
            sqlDataAdap.Fill(dtRecord);
            con.Close();

            //populate rows
            string row = "";
            for (int i = 0; i < dtRecord.Rows.Count; i++)
            {
                row = "";
                for (int j = 0; j < dtRecord.Columns.Count; j++)
                {
                    row += dtRecord.Rows[i][j].ToString() + " ";
                }
                combo.Items.Add(row.Trim());
            }
        }//Combobox items clear and fill (refresh)
        //id getters
        public int getclient_id()
        {
            //get selected item id from selected row
            DataRowView rowview = ClientsCatalog.SelectedItem as DataRowView;
            return int.Parse(rowview.Row["ID"].ToString());
        }
        public int getorder_id()
        {
            //get selected item id from selected row
            DataRowView rowview = OrdersCatalog.SelectedItem as DataRowView;
            return int.Parse(rowview.Row["ID"].ToString());
        }
        //FormTab
        private void AddOrder(object sender, MouseButtonEventArgs e)
        {
            //Order needs: car_id, client_id, rent_date, due_date.

            //dates validation.
            DateTime RentDate;
            if (DateTime.TryParse(OrderFormRentDate.Text, out RentDate)) ;
            else
            {
                message("Error: Malformed rent date!");
                return;
            }
            DateTime DueDate;
            if (DateTime.TryParse(OrderFormDueDate.Text, out DueDate)) ;
            else
            {
                message("Error: Malformed due date!");
                return;
            }
            if (DueDate < RentDate) {
                message("Error: Due date older than rent date!");
            }
            string client_id = OrderFormClientLNFNID.Text.Split(" ").Last();
            string car_id = OrderFormCarID.Text.Split(" ").Last();
            //add order
            try
            {
                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"Insert into Orders (client_id,Car_id,rent_date,due_date) " +
                                "values(@client_id,@Car_id,@rent_date,@due_date)";
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@client_id", client_id);
                        cmd.Parameters.AddWithValue("@Car_id", car_id);
                        cmd.Parameters.AddWithValue("@rent_date", RentDate);
                        cmd.Parameters.AddWithValue("@due_date", DueDate);
                        message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                        OrdersGridRefresh(null, null);
                        OrderClearForm();
                        message("Rental registered");
                    }
                }
            }
            catch (Exception ex)
            {
                exception(ex);
            }
        }
        private void UpdateOrder(object sender, MouseButtonEventArgs e) {
            //Order needs: car_id, client_id, rent_date, due_date.

            //dates validation.
            DateTime RentDate;
            if (DateTime.TryParse(OrderFormRentDate.Text, out RentDate)) ;
            else
            {
                message("Error: Malformed rent date!");
                return;
            }
            DateTime DueDate;
            if (DateTime.TryParse(OrderFormDueDate.Text, out DueDate)) ;
            else
            {
                message("Error: Malformed due date!");
                return;
            }
            if (DueDate < RentDate)
            {
                message("Error: Due date older than rent date!");
            }
            string client_id = OrderFormClientLNFNID.Text.Split(" ").Last();
            string car_id = OrderFormCarID.Text.Split(" ").Last();
            //update order
            try
            {
                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"update Orders 
                                set client_id = @ClientId,
                                Car_id = @CarId, 
                                rent_date = @RentDate, 
                                due_date = @DueDate 
                                where id == @OrderId";
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@ClientId", client_id);
                        cmd.Parameters.AddWithValue("@CarId", car_id);
                        cmd.Parameters.AddWithValue("@RentDate", RentDate);
                        cmd.Parameters.AddWithValue("@DueDate", DueDate);
                        log("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                        OrdersGridRefresh(null, null);
                        OrderClearForm();
                        message("Rental Updated");
                    }
                }
            }
            catch (Exception ex)
            {
                exception(ex);
            }
        }
        private void AddClient(object sender, MouseButtonEventArgs e)
        {
            //phone
            Regex rg = new Regex(@"^[\+]*?[0-9\-]+$");
            MatchCollection matched = rg.Matches(ClientFormPhone.Text);
            if (matched.Count == 0) 
            { 
                message("Error: Malformed phone number");
                return;
            }
            else
                ClientFormPhone.Text.Trim();
            
            //last name
            rg = new Regex(@"^[a-zA-Z-\s]+$");
            matched = rg.Matches(ClientFormLastName.Text);
            if (matched.Count == 0)
            {
                message("Error: Malformed last name");
                return;
            }
            else
                ClientFormLastName.Text.Trim();

            //first name
            rg = new Regex(@"^[a-zA-Z-\s]+$");
            matched = rg.Matches(ClientFormFirstName.Text);
            if (matched.Count == 0)
            {
                message("Error: Malformed first name");
                return;
            }
            else
                ClientFormFirstName.Text.Trim();

            //email
            rg = new Regex(@"[^@ \t\r\n]+@[^@ \t\r\n]+\.[^@ \t\r\n]+");
            matched = rg.Matches(ClientFormEmail.Text);
            if (matched.Count == 0)
            {
                message("Error: Malformed e-mail");
                return;
            }
            else
                ClientFormEmail.Text.Trim();

                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"INSERT INTO clients(phone,email,first_name, last_name) " +
                        "VALUES(@phone,@email,@first_name, @last_name)";
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@phone", ClientFormPhone.Text);
                        cmd.Parameters.AddWithValue("@email", ClientFormEmail.Text);
                        cmd.Parameters.AddWithValue("@first_name", ClientFormFirstName.Text);
                        cmd.Parameters.AddWithValue("@last_name", ClientFormLastName.Text);
                        log("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                        //refresh grid
                        ClientsGridRefresh(null, null);
                        ClientsComboboxRefresh();
                        ClientClearForm();
                        message("Client added");
                    }
                }
            
        }
        private void UpdateClient(object sender, MouseButtonEventArgs e) {
            using (var connection = new SqlConnection(connectionstring))
            {
                connection.Open();
                var sql = @"update clients set phone=@phone, email=@email, first_name=@first_name, last_name=@last_name " +
                    "where id==@id";
                using (var cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", ClientFormID.Text);
                    cmd.Parameters.AddWithValue("@phone", ClientFormPhone.Text);
                    cmd.Parameters.AddWithValue("@email", ClientFormEmail.Text);
                    cmd.Parameters.AddWithValue("@first_name", ClientFormFirstName.Text);
                    cmd.Parameters.AddWithValue("@last_name", ClientFormLastName.Text);
                    message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                    //refresh grid
                    ClientsGridRefresh(null, null);
                    ClientsComboboxRefresh();
                    message("Client updated");
                }
            }
        }
        private void AddCar(object sender, MouseButtonEventArgs e)
        {
            /*
            //get country id from combobox
            string country_id = "1";
            if (CarFormCountryNameID.Text != "- 1") country_id = CarFormCountryNameID.Text.Split(' ').Last();
            //get year
            string year = "0";
            if (CarFormYear.Text != "") year = CarFormYear.Text;
            //get duration
            string duration = "0";
            if (CarFormDuration.Text != "") duration = CarFormDuration.Text;
            //get age
            string age = "0";
            if (CarFormAge.Text != "") age = CarFormAge.Text;
            //get total count of copies
            string copies_total = "1";
            if (CarFormCopiesTotal.Text != "") copies_total = CarFormCopiesTotal.Text;
            //get count of copies left
            string copies_left = "1";
            if (CarFormCopiesLeft.Text != "") copies_left = CarFormCopiesLeft.Text;
            //get rental price
            string price = "0";
            if (CarFormPrice.Text != "") price = CarFormPrice.Text;
            //get plot premise
            string plot = "";
            if (CarFormPlot.Text != "") plot = CarFormPlot.Text;
            //get lang_id from combobox
            string lang_id = "1";
            if (CarFormLangNameID.Text != "- 1") lang_id = CarFormLangNameID.Text.Split(' ').Last();
            //get actor_id from combobox
            string actor_id = "1";
            if (CarFormActorLNFNID.Text != "- 1") actor_id = CarFormActorLNFNID.Text.Split(' ').Last();
            //get director_id from combobox
            string director_id = "1";
            if (CarFormDirectorLNFNID.Text != "- 1") director_id = CarFormDirectorLNFNID.Text.Split(' ').Last();
            //get format_id from combobox
            string format_id = "1";
            if (CarFormFormatNameID.Text != "- 1") format_id = CarFormFormatNameID.Text.Split(' ').Last();
            //get genre_id from combobox
            string genre_id = "1";
            if (CarFormFormatNameID.Text != "- 1") genre_id = CarFormGenreNameID.Text.Split(' ').Last();

            //add mode
            if (edit_mode == false && CarFormTitle.Text != "")
            {
                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"INSERT INTO Cars (name,year,country_id,duration,age,total_count,price,left_count,plot,lang_id,actor_id,director_id,format_id,genre_id) " +
                        "VALUES(@name,@year,@country_id,@duration,@age,@total_count,@price,@left_count,@plot,@lang_id,@actor_id,@director_id,@format_id,@genre_id)";
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", CarFormTitle.Text);
                        cmd.Parameters.AddWithValue("@year", year);
                        cmd.Parameters.AddWithValue("@country_id", country_id);
                        cmd.Parameters.AddWithValue("@duration", duration);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@total_count", copies_total);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@left_count", copies_left);
                        cmd.Parameters.AddWithValue("@plot", plot);
                        cmd.Parameters.AddWithValue("@lang_id", lang_id);
                        cmd.Parameters.AddWithValue("@actor_id", actor_id);
                        cmd.Parameters.AddWithValue("@director_id", director_id);
                        cmd.Parameters.AddWithValue("@format_id", format_id);
                        cmd.Parameters.AddWithValue("@genre_id", genre_id);
                        //MessageBox.Show("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                        message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                        //CarsGridRefresh(null, null);
                        CarClearForm();
                    }
                }
            }
            //add mode no title set
            else if (edit_mode == false && CarFormTitle.Text == "") message("Fill Car title"); //MessageBox.Show("Fill Car title");
            //edit mode
            else if (edit_mode = true && CarFormID.Text != "")
            {
                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"update Cars set name=@name,year=@year,country_id=@country_id,duration=@duration,age=@age," +
                        "total_count=@total_count,price=@price,left_count=@left_count,plot=@plot,lang_id=@lang_id," +
                        "actor_id=@actor_id,director_id=@director_id,format_id=@format_id,genre_id=@genre_id " +
                        "where id=@id";
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", CarFormID.Text);
                        cmd.Parameters.AddWithValue("@name", CarFormTitle.Text);
                        cmd.Parameters.AddWithValue("@year", year);
                        cmd.Parameters.AddWithValue("@country_id", country_id);
                        cmd.Parameters.AddWithValue("@duration", duration);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@total_count", copies_total);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@left_count", copies_left);
                        cmd.Parameters.AddWithValue("@plot", plot);
                        cmd.Parameters.AddWithValue("@lang_id", lang_id);
                        cmd.Parameters.AddWithValue("@actor_id", actor_id);
                        cmd.Parameters.AddWithValue("@director_id", director_id);
                        cmd.Parameters.AddWithValue("@format_id", format_id);
                        cmd.Parameters.AddWithValue("@genre_id", genre_id);
                        //MessageBox.Show("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                        message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                        //CarsGridRefresh(null, null);
                    }
                }
            }
            else message("Car id not set. Use edit context menu option from Cars catalog"); //MessageBox.Show("Car id not set. Use edit context menu option from Cars catalog");
            */
        }
        private void UpdateCar(object sender, MouseButtonEventArgs e) { }
        //Clearing Forms
        public void CarClearForm()
        {
            CarFormID.Text = null;
            CarFormBrand.Text = null;
            CarFormYear.Text = null;
            CarFormModel.Text = null;
            CarFormRegistration.Text = null;
            CarFormRentPrice.Text = null;
            CarFormEngine.Text = null;
            CarFormPower.Text = null;
            CarFormBodyTypeNameID.Text = null;
            CarFormFuelTypeNameID.Text = null;
        }
        public void ClientClearForm()
        {
            ClientFormID.Text = null;
            ClientFormLastName.Text = null;
            ClientFormFirstName.Text = null;
            ClientFormEmail.Text = null;
            ClientFormPhone.Text = null;
        }
        public void OrderClearForm()
        {
            OrderFormID.Text = null;
            OrderFormCarID.Text = null;
            OrderFormClientLNFNID.Text = null;
            //dates
            OrderFormRentDate.Text = null;
            OrderFormDueDate.Text = null;
            OrderFormReturnDate.Text = null;
        }
        //CarsTab context menu 
        private void CarsItem_rent(object sender, RoutedEventArgs e) 
        {
            Tabs.SelectedIndex = 5-1;
            FormTabs.SelectedIndex = 3-1;
            OrderClearForm();
            Car car = CarGallery.SelectedItem as Car;
            OrderFormCarID.Text = car.id.ToString();

            message("Car id filled. Continue in order form panel.");
        }
        private void CarsItem_edit(object sender, RoutedEventArgs e)
        {
            Tabs.SelectedIndex = 5-1;
            FormTabs.SelectedIndex = 1-1;
            CarClearForm();
            Car car = CarGallery.SelectedItem as Car;

            CarFormID.Text = car.id.ToString();
            CarFormBrand.Text = car.brand;
            CarFormYear.Text = car.year.ToString();
            CarFormModel.Text = car.model;
            CarFormRegistration.Text = car.registration;
            CarFormRentPrice.Text = car.rent_price.ToString();
            CarFormEngine.Text = car.engine.ToString();
            CarFormPower.Text = car.power.ToString();
            CarFormBodyTypeNameID.Text = car.body_type;
            CarFormFuelTypeNameID.Text = car.fuel_type;

            message("Car form filled. Continue in car form panel.");
        }
        private void CarsItem_delete(object sender, RoutedEventArgs e)//TODO 
        {
            using (var connection = new SqlConnection(connectionstring))
            {
                Car car = CarGallery.SelectedItem as Car;
                int car_id = car.id;
                connection.Open();
                var query = @"delete from cars
						WHERE id = @id";
                var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@id", getclient_id());
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception /*ex*/)
                {
                    message("Couldn't remove row referenced from other row.");
                }
            }
            ClientsGridRefresh(null, null);
        }
        //ClientsTab context menu
        private void ClientItem_edit(object sender, RoutedEventArgs e)
        {
            Tabs.SelectedIndex = 5-1;
            FormTabs.SelectedIndex = 2-1;
            ClientClearForm();
            
            //fill form
            ClientFormID.Text = getclient_id().ToString();
            DataRowView rowview = ClientsCatalog.SelectedItem as DataRowView;
            ClientFormLastName.Text = rowview.Row["Last name"].ToString();
            ClientFormFirstName.Text = rowview.Row["First name"].ToString();
            ClientFormEmail.Text = rowview.Row["Email"].ToString();
            ClientFormPhone.Text = rowview.Row["Phone"].ToString();

            message("Client data set. Submit in admin panel.");
        }
        private void ClientItem_delete(object sender, RoutedEventArgs e)
        {
            using (var connection = new SqlConnection(connectionstring))
            {
                connection.Open();
                var query = @"delete from clients
						WHERE id = @id";
                var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@id", getclient_id());
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception /*ex*/)
                {
                    message("Couldn't remove row referenced from other row.");
                }
            }
            ClientsGridRefresh(null, null);
        }
        //OrdersTab context menu
        private void OrderItem_return(object sender, RoutedEventArgs e)
        {
            Tabs.SelectedIndex = 5-1;
            FormTabs.SelectedIndex = 3 - 1;
            //get selected row
            DataRowView rowview = OrdersCatalog.SelectedItem as DataRowView;
            //check null on return date
            string is_returned = rowview.Row["Return date"].ToString();

            //ensure Car is not returned
            if (is_returned != null || is_returned != "")
            {
                //get order id
                int order_id = getorder_id();

                //set Car order return date
                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"update orders set return_date=GETDATE() WHERE id = @id";
                    var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@id", order_id);
                    cmd.ExecuteNonQuery();
                }
                OrdersGridRefresh(null, null);
            }
            else
            {
                message("Car already returned");
            }
        }
        private void OrderItem_edit(object sender, RoutedEventArgs e)
        {
            Tabs.SelectedIndex = 5;
            FormTabs.SelectedIndex = 3;
            OrderClearForm();
            //fill form
            DataRowView rowview = OrdersCatalog.SelectedItem as DataRowView;
            //get order id
            OrderFormID.Text = getorder_id().ToString();

            //get Car id
            string Car_id = rowview.Row["Car"].ToString().Split().Last();
            OrderFormCarID.Text = Car_id;

            //get client name id
            string client = rowview.Row["Client"].ToString();
            OrderFormClientLNFNID.Text = client;

            //get rent date
            string rent_date = rowview.Row["Rent date"].ToString();
            OrderFormRentDate.Text = rent_date;

            //get due date
            string due_date = rowview.Row["Due date"].ToString();
            OrderFormDueDate.Text = due_date;

            //get return date
            string return_date = rowview.Row["Return date"].ToString();
            OrderFormReturnDate.Text = return_date;

            message("Order form filled. Continue in order form panel.");
        }
        private void OrderItem_delete(object sender, RoutedEventArgs e)
        {
            using (var connection = new SqlConnection(connectionstring))
            {
                connection.Open();
                var sql = @"delete from orders
						WHERE id = @id";
                var cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@id", getorder_id());
                message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
            }
            OrdersGridRefresh(null, null);
        }
        private void ListTables(object sender, MouseButtonEventArgs e)
        {
            /*
            MessageBox.Show("Available tables:\n" +
                "Cars\n" +
                "Clients\n" +
                "Orders\n" +
                "Actors\n" +
                "Directors\n" +
                "Formats\n" +
                "Countries\n" +
                "Langs (languages)");
            */
            message("Available tables:\n" +
                "Cars\n" +
                "Clients\n" +
                "Orders\n" +
                "Actors\n" +
                "Directors\n" +
                "Formats\n" +
                "Countries\n" +
                "Langs (languages)");
        }
        //AttributePanel
        //fuel_types
        private void AddFuelType(object sender, MouseButtonEventArgs e)
        {
            using (var connection = new SqlConnection(connectionstring))
            {
                connection.Open();
                var sql = @"INSERT INTO fuel_types(id, name) VALUES(@id, @name)";
                using (var cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@name", BodyTypeName.Text);
                    message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                }
            }
            //refresh actors combobox
            ComboboxRefresh(SelectFuelTypeIDN, "select name, id from body_types");
        }
        private void UpdateFuelType(object sender, MouseButtonEventArgs e)
        {
            if (SelectFuelTypeIDN.Text != "")
            {
                MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Are you sure?", "Delete Confirmation", System.Windows.MessageBoxButton.YesNo);
                if (messageBoxResult == MessageBoxResult.No) { return; }
                string id = SelectFuelTypeIDN.Text.Split(' ').Last();

                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"UPDATE fuel_types
						SET name = @name,
						WHERE id = @id";
                    var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@name", FuelTypeName.Text);
                    cmd.Parameters.AddWithValue("@id", id);
                    message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                }
                //refresh actors combobox
                ComboboxRefresh(SelectFuelTypeIDN, "select name, id from fuel_types");
            }
            else message("No item selected");
        }
        private void DeleteFuelType(object sender, MouseButtonEventArgs e)
        {
            if (SelectFuelTypeIDN.Text != "")
            {
                MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Are you sure attribute is not in use?", "Delete Confirmation", System.Windows.MessageBoxButton.YesNo);
                if (messageBoxResult == MessageBoxResult.No) { return; }

                string id = SelectFuelTypeIDN.Text.Split(' ').Last();

                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"delete from fuel_types
						WHERE id = @id";
                    var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@id", id);
                    try
                    {
                        message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                    }
                    catch (Exception ex) {
                        //message(ex.Message);
                        message("Deletion failed: Attribute is still in use");
                    }
                }
                //refresh actors combobox
                ComboboxRefresh(SelectFuelTypeIDN, "select name, id from fuel_types");
            }
            else message("No item selected");
        }
        //body_types
        private void AddBodyType(object sender, MouseButtonEventArgs e)
        {
            using (var connection = new SqlConnection(connectionstring))
            {
                connection.Open();
                var sql = @"INSERT INTO body_types(id, name) VALUES(@id, @name)";
                using (var cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@name", BodyTypeName.Text);
                    message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                }
            }
            //refresh directors combobox
            ComboboxRefresh(SelectBodyTypeIDN, "select name, id from body_types");
        }
        private void UpdateBodyType(object sender, MouseButtonEventArgs e)
        {
            if (SelectBodyTypeIDN.Text != "")
            {
                MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Are you sure?", "Delete Confirmation", System.Windows.MessageBoxButton.YesNo);
                if (messageBoxResult == MessageBoxResult.No) { return; }
                string id = SelectBodyTypeIDN.Text.Split(' ').Last();

                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"UPDATE body_types
						SET name = @name,
						WHERE id = @id";
                    var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@name", BodyTypeName.Text);
                    cmd.Parameters.AddWithValue("@id", id);
                    message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                }
                //refresh actors combobox
                ComboboxRefresh(SelectBodyTypeIDN, "select name, id from body_types");
            }
            else message("No item selected");
        }
        private void DeleteBodyType(object sender, MouseButtonEventArgs e)
        {
            if (SelectBodyTypeIDN.Text != "")
            {
                MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Are you sure attribute is not in use?", "Delete Confirmation", System.Windows.MessageBoxButton.YesNo);
                if (messageBoxResult == MessageBoxResult.No) { return; }

                string id = SelectBodyTypeIDN.Text.Split(' ').Last();

                using (var connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    var sql = @"delete from body_types
						WHERE id = @id";
                    var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@id", id);
                    try
                    {
                        message("Rows affected: " + cmd.ExecuteNonQuery().ToString());
                    }
                    catch (Exception ex)
                    {
                        //message(ex.Message);
                        message("Deletion failed: Attribute is still in use");
                    }
                }
                //refresh actors combobox
                ComboboxRefresh(SelectBodyTypeIDN, "select name, id from body_types");
            }
            else message("No item selected");
        }
        //row counters
        private void CarsCatalog_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            //CarsCount.Text = "Rows: " + CarsCatalog.Items.Count.ToString();
        }
        private void ClientsCatalog_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            ClientsCount.Text = "Rows: " + ClientsCatalog.Items.Count.ToString();
        }
        private void OrdersCatalog_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            OrdersCount.Text = "Rows: " + OrdersCatalog.Items.Count.ToString();
        }
    }
}