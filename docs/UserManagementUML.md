# User Management UML

## User

Attributes:
- Id
- Name
- Email
- RoleId

## Role

Attributes:
- Id
- RoleName

## Relationship

A User belongs to one Role.

User --> Role
