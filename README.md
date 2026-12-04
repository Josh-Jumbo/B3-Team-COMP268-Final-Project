# About WWI-API

WWI-API is an ASP.NET Core Web API for the Wide World Importers
Customer Order Portal.

The API uses Entity Framework Core to access the Wide World
Importers database. It follows repository and service patterns,
with Data Transfer Objects (DTOs) defining the data exchanged
with the front end.

# The Development Team

Team name: B3 Team

| Member | Role |

| Blessing Josh-Jumbo | Operations Specialist |
| Adebayo Onajoko | Developer |
| Basit Olawale | Developer |

# Project Vision

Our vision is to provide Wide World Importers customers with a
convenient self-service portal that gives them greater control
over their purchasing activities. The portal will simplify
customer experience and reduce reliance on customer service.

# Current Features

The team is implementing the following user stories in this iteration.

## View Complete Order History

As a customer, I want to browse beyond my five most recent
orders so that I can review older purchases.

- Search by customer name or customer ID in a separate Orders portal.
- Display only orders belonging to the selected customer.
- Display up to five orders per page, newest first.
- Use Next and Previous buttons to browse the order history.
- Disable Previous on the first page and Next on the last page.

## Reorder Previous Items

As a customer, I want to select items from a previous order to
start a new order so that I can purchase them again without
entering everything manually.

- Select Reorder on a previous order.
- Populate a new order form with the previous items and quantities.
- Allow quantity changes and item removal.
- Save the new order only after confirmation.

# Branching Convention

The team names branches after the team member doing the work.
A story identifier may be added when needed.

Examples:

- Blessing
- Adebayo
- Basit-story1

This convention identifies who is responsible for each branch.
Commit messages and pull requests describe the changes made.

Team members work on their own branches and create pull requests
through Visual Studio to merge changes into main. Another team
member reviews each pull request before merging. The team works
together to resolve any merge conflicts.