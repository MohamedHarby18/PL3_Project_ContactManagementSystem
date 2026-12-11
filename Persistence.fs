module ContactPersistence

open System
open System.IO
open System.Text.Json
open Domain

// DTO: a simple type used for JSON serialization.
type ContactDto() =
    member val Id = 0 with get, set
    member val Name = "" with get, set
    member val Phone = "" with get, set
    member val Email = "" with get, set

let private filePath =
    Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ContactManagementSystem",
        "contacts.json"
    )

let private jsonOptions = JsonSerializerOptions(WriteIndented = true)

let private toDto (contact: Contact) =
    let dto = ContactDto()
    dto.Id <- contact.Id
    dto.Name <- contact.Name
    dto.Phone <- contact.Phone
    dto.Email <- contact.Email
    dto

let private safeString (value: string) = if isNull value then "" else value

let private fromDto (dto: ContactDto) : Contact =
    {
        Id = dto.Id
        Name = safeString dto.Name
        Phone = safeString dto.Phone
        Email = safeString dto.Email
    }

// Save contacts to JSON.
let saveContacts (book: ContactBook) : Result<unit, string> =
    try
        let directory = Path.GetDirectoryName(filePath)
        Directory.CreateDirectory(directory) |> ignore

        let contacts = book |> Map.toList |> List.map snd |> List.map toDto

        let json = JsonSerializer.Serialize(contacts, jsonOptions)

        File.WriteAllText(filePath, json)

        Ok()
    with ex ->
        Error ex.Message

// Load contacts from JSON.
let loadContacts () : Result<ContactBook, string> =
    try
        if not (File.Exists filePath) then
            Ok Map.empty
        else
            let json = File.ReadAllText(filePath)

            if String.IsNullOrWhiteSpace json then
                Ok Map.empty
            else
                let contacts = JsonSerializer.Deserialize<ContactDto array>(json, jsonOptions)

                if isNull contacts then
                    Error "The contacts file is empty or invalid."
                else
                    let ids = contacts |> Array.map (fun contact -> contact.Id)

                    if (Array.distinct ids).Length <> ids.Length then
                        Error "The contacts file contains duplicate IDs."
                    else
                        let book =
                            contacts
                            |> Array.map (fun dto ->
                                let contact = fromDto dto
                                (contact.Id, contact))
                            |> Map.ofArray

                        Ok book

    with ex ->
        Error ex.Message
