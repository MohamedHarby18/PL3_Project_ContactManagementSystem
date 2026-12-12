namespace ContactManager

open System

type Contact =
    { Id: int
      Name: string
      Phone: string
      Email: string
      CreatedAt: DateTime
      PhotoPath: string option }

type Theme =
    | Dark
    | Sunset

type Page =
    | Contacts
    | AddContact
    | Statistics
    | Settings

type AppSettings =
    { Theme: Theme
      Accent: string
      BackgroundPath: string option
      AnimationsEnabled: bool }

module Defaults =
    let settings =
        { Theme = Dark
          Accent = "#7C4DFF"
          BackgroundPath = None
          AnimationsEnabled = true }
