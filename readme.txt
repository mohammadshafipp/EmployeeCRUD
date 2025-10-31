To setup and run the EmployeeCRUD project on any machine, take the following steps:

Step 1 : Create the database
	* Find the following sql file in the project
		/Data/DatabaseMigration.sql
	* Open the file and execute it on SQL Server Management Studio
		The script will be create database called 'EmployeeDB'
		and create table called 'tbl_Employee'
	* Verify that the Database in SQL Server

Step 2 : Update the connection string
	* Open the appsettings.json file
	* Change the connection string to match the SQL Server configuration

Step 3 : Run the project	


* The project is focused to perform the CRUD operation of an Employee details.
* We can create new employees
* Edit, Delete or View any Employees
* Search for employees by Employee Name
* Clear button to reset the filter
* Email validation to keep the email of employees be unique
* Date validation to make sure employee joining date is not in future