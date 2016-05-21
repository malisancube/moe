README.txt
=============

Notes
------------------
This is a work in progress file which will eventually become a document that a developer or implementer of the system can review and learn about the decisions made in the design of this application.


Project Structure
--------------------
Tha database string for development is on Data Source=(LocalDb)\MSSQLLocalDB in the Web.config file. On determining the best migration strategy we will 
upgrade the production one.



Todo
------------------
- Get acceptance for the UX (14-10-2015)
- Determine best way to enable editing grids. Popup dialog prefered
- Add logging infrastructure for errors, information and unhandled exceptions
- Place performance benchmarks to enable improvement measurements
- Replicate UX design to other specific views 
- Add more tests for 
	*Performance
	*Static analysis
- Refactor Migrations to fewer steps after final database model design
- Follow a better branching model for features. GitFlow, Pull Requests and Build Server
- Create dashboard for features and tasks with relation to branches in repository
- Consider materialised views for complex queries and jobs to populate them. After benchmarking if the performance tweaks have not yielded 20% improvement

Done
----------------
- Develop initial stable Projects UX
- Cleanup MVC3 components and mantain a pure MVC5 structure
- Improve Migrations
- Restructure the project and separate cross cutting concerns to core project
- Consider using an in-memory queue and background task for persistence. CQRS
- Create infrastructure for in-memory jobs for sending emails, notifications.
- Create caching infrastructure for performance improvement
- Create a trigger mechanism (Pub/Sub) for starting jobs and broadcasting messages
- Upgrade the solution to new .NET 4.5 
  * Enables async calls
  * Based on Owin a more flexible Http pipeline. Details http://www.asp.net/aspnet/overview/owin-and-katana/an-overview-of-project-katana
- Add initial testable Repository pattern and cache
- Apply new Repository and cache to controllers
- Add unit tests to core infrastructure

Requirements
---------------
* Memory will play vital role in the application as Caching, Jobs, Persistence, Queing, Messaging will happen in the memory. 16GB minimum.



Questions
----------------
- Implications of a build server. Azure?
- What kinds of notifications will the application send
- Determine the hardware that will run the application. Specs vs potential number of users. 
