This project has number of features :
   - it's built with Angular 19
   - Protected client routes
   - Protectec server routes
   - supports both OAUth (Google) and JWT token authentication
   - uses ASP.NET identity to provide framework for users, roles and policies
   - Back-end follows clean architecture in its project structure
   - Posts appear only to authnticated users
   - different roles have different screens (hidden from each other currently we have "user" and "admin" roles tested)
   - added interceptor in client side to add the token with every request automatically
   - a client side valdidation for tweet text character counter that validates text doesn't exceed 140 character long
   - added image preview to preview image before adding and validation is added to accept only up to 2MB images
   - Posts are gone through two steps :
       1- user post a tweet, it's validated and saved to DB with status "P" which is "under processing"
       2- after saving to Blob storage "temp-storage" a message is added to the message queue with postid and image
       3- a worker process listens to the queue for any incoming message then it reads the image from temp place,
     converts it to a .webp format and saves the image in the "final location" and calls API to update the post status to 'A' which is active
     and the updated path for the webp image
     
Areas of imporvements :
  - client side styling
  - Adding Unit tests (started but didn't complete it)
  - signalR connection from server to client so that client is updated with any new post reight away (currently,a call is done every 5 seconds)
  - unified messaging from server to client and showing more customer-friendly messages
  -  changing the worker process to Azure FUnction APP for a cloud managed solution (currently, the function is created but didn't continue this path )

    
How to use this project:
  - get latest version of the code (client and server) on local machine
  - Get google clientId for google authentication
  - Get Azure Storage account connection string
  - in Azure sotrage account, create queue and 2 containers one for temp location and one for the final location
  - update appsettings in both web API and worker process
  - client side update with the server URL and do the same in web api infrastucture project updat the client URL in CORS settings
  - run the migrations against "infrastructure" project to create the DB with its tables
