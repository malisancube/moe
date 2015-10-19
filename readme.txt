README.txt
=============

Notes
------------------
This is a work in progress file whic will eventually become a document that a developer or implementer of the system can review and 
learn about the decisions made in the design of this application.


Project Structure
--------------------
Tha database string for development is on Data Source=(LocalDb)\MSSQLLocalDB in the Web.config file. On determining the best migration strategy we will 
upgrade the production one.




Todo
------------------
- Get acceptance for the UX (14-10-2015)
- Develop initial stable Projects UX
- Find best was to enable editing grids. Popup dialog prefered
- Place performance benchmarks to enable improvement measurements
- Replicate UX design to other specific views 
- Cleanup MVC3 components and mantain a pure MVC5 structure
- Add more tests for 
	*Performance
	*Static analysis
- Restructre the project
- Improve Migrations

- Consider using an in-memory queue and background task for persistence. CQRS
- Consider materialised views for complex queries and jobs to populate them. After benchmarking if the performance tweaks have not yielded 20% improvement

Done
----------------
- Upgrade the solution to new .NET. 
  * Enables async calls
  * Based on Owin a more flexible Http pipeline. Details http://www.asp.net/aspnet/overview/owin-and-katana/an-overview-of-project-katana
- Add initial testable Repository pattern and cache
- Apply new Repository and cache to controllers

Requirements
* Memory will play vital role in the application as Caching, Jobs, Persistence, Queing, Messaging will happen in the memory. 16GB minimum.



Questions
----------------
- Determine if the application will send emails
- What kinds of notifications will the application send
- Determine the hardware that will run the application. Specs vs potential number of users. 
