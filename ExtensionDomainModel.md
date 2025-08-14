# Extention Domain Model

```
User story 1.
As a system administrator,
I want my users to have to create a user account with an email address and a password.
```

| Classes   | Methods/Properties                | Scenario                                  | Outputs         |
|-----------|-----------------------------------|-------------------------------------------|-----------------|
| Account   | Email, Password, Disabled, CanLogin         | Create account, attempt login              | Account created, login feedback (success, invalid credentials, or disabled account) |

```
User story 2.
I want them to receive an "invalid password" message if they provide a
password less than 8 characters in length.
```
| Classes   | Methods/Properties                | Scenario                                  | Outputs         |
|-----------|-----------------------------------|-------------------------------------------|-----------------|
| Account   | Password (setter)                 | Set password shorter than 8 characters     | Exception: "invalid password"                |

```
User story 3.
I want them to receive an "invalid email" message if they provide an email
address without an @ symbol in it.
```
| Classes   | Methods/Properties                | Scenario                                  | Outputs         |
|-----------|-----------------------------------|-------------------------------------------|-----------------|
| Account   | Email (setter)                    | Set email without '@' symbol               | Exception: "Invalid email address."          |

```
User story 4.
I want new accounts to be disabled by default until I manually set them as enabled.
```
| Classes   | Methods/Properties                | Scenario                                  | Outputs         |
|-----------|-----------------------------------|-------------------------------------------|-----------------|
| Account   | Disabled                          | Create new account                        | Disabled = true by default                   |

```
User story 5.
I want users to know if they are able to log in or not based on whether their
account is enabled or disabled.
```
| Classes   | Methods/Properties                | Scenario                                  | Outputs         |
|-----------|-----------------------------------|-------------------------------------------|-----------------|
| Account   | CanLogin                          | Attempt login with enabled/disabled account | Message: "Account is disabled." or "Login successful." |