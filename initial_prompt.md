my goal is building a simple api to be used as an exercise for developers to learn to use copilot and do context engineering.

I want to build a simple database with these tables:
- courses
- classes (one course can be thaught in several classes)
- users (students, teachers, administrators, managers)
- enrollments (students can enroll in classes)
Dcide on the fields for each table, and the relationships between them. For example, a course can have multiple classes, each class has one teacher assigned, and students can sign up for classes.
Users will be free to register and log in to the system, and they will have different roles (student, teacher, administrator, manager) that will determine their permissions and access to different features of the API.
The administrator will be able to manage users and roles. The user and password of the administrator will be set in the configuration file.
The manager will be able to manage courses, classes and teachers.

The technology will be CSharp with .NET, and we will use Entity Framework for the database interactions. The API will be built using ASP.NET Core Web API. Decide the database schema and the relationships between the tables, and then create the necessary models and DbContext for Entity Framework.
The database engine will be SQLite for simplicity, and we will use code-first migrations to create the database schema.
The unit test framework will be MSTest, and we will write unit tests for the API endpoints to ensure they are working correctly.

I want to start the class with a repo that has the sqlite tables and some context engineering done. architecture files, instructions and two custom agents already created:
- One of the custom agents will be called 'endpoint-builder' and it will be responsible for building the API endpoints to interact with the tables.
- The other custom agent will be called 'test-architect' and it will be responsible for building the unit tests, maintain the test platform for the API endpoints, running them and reporting the results.

IN the start of the workshop, I will explain the architecture of the project, the folder structure, and how to use the custom agents. I will also provide instructions on how to set up the development environment and how to run the API and the tests.
The first exercise will be using this custom agent to build the API endpoints to do CRUD and search operations in this tables.
For this there should already exist:
- the tables
- the custom agents instructions and implementation for 'endpoint-builder' and 'test-architect'
- tables: courses, classes (one course can have several classes), teachers (each class has a teacher assigned), students
- The needed configs including admin login.
- a command to init the database with some sample data for testing.
- A setup guide for the development environment.
- Instruction for exercises. The goal is teaching users how to use copilot and do context engineering to build the API endpoints and the unit tests and build other agents.