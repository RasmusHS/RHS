# Personal Website
This project has 2 main purposes.
1. Function as a portfolio.
2. Learning how real software gets shipped to production.

# Documentation
WIP

# Plans
- [ ] Refactor project to a extended vertical slice.
	- [ ] Cut down to frontend, api, domain, persistence, and database
		- [ ] Switch to postgres
		- [ ] Delete all tests. New ones will be implemented as the refactor moves along
		- [ ] Remove Mediatr entirely
		- [ ] Cut domain down to 2 entities. ProfileEntity (formerly ResumeEntity) and ProjectEntity
	- [ ] Implement OneOf package to the api
		- [ ] Implement an error wrapper
	- [ ] Minimal api endpoints. Each endpoint is a static method in its own file.
		- [ ] Add a Get for getting a single profile with all projects
		- [ ] Add a Get for getting a profile's projects filtered by if they're featured or not. The rest of a project's data should also be preloaded.
		- [ ] Add a Get for getting a single project
	- [ ] Frontend 
		- [ ] Use blazor
		- [ ] Settle on a design 
			- [ ] Dark mode as a default
			- [ ] Pitch black background
			- [ ] Text cards, buttons and any other ui element gets a dark gray background to stand out from the black backgroup
			- [ ] Rule of thumb: The closer an element is to the foreground, the lighter the gray background is compared to the one before
	- [ ] Infrastructure
		- [ ] Update dockerfiles and docker compose
		- [ ] Volume for media files (./media:/app/media)
		- [ ] Setup HTTPS/TLS (Traefik?)
		- [ ] Setup secrets management for db access and api access
- [ ] Deployment 
	- [ ] Tag based deployment to Hetzner via GitHub Actions
