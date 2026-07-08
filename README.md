# MvcMovie
ASP.NET Core MVC


Things learned
MVC architecture
	model - class that represents the data, not a data storage method
			just the inbetween of user & database
			retrieve data = database -> model -> user
			store data = user -> model -> database
	view - ui that displays the model data
	controller - handles and responds to user input and interaction
	viewmodel - specific model for specific view, catering towards the need of view with certain data
 UI logic belongs in the view. Input logic belongs in the controller. Business logic belongs in the model

Form tag helper
	auto appends GET / POST method at appropriate links when they are ommitted
	<a> -> GET (Index.cshtml)
	<form> -> POST (Edit.cshtml)


Tech/Concept learned & used
C#
.net 9
ASP.NET Core
MVC