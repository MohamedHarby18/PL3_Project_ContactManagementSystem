module ContactService

open System
open System.Text
open System.Text.RegularExpressions
open Domain

type AddError =
    | EmptyName
    | InvalidName
    | InvalidPhone
    | InvalidEmail
    | DuplicatePhone

type UpdateError =
    | ContactNotFound
    | UpdateValidationError of AddError

type DeleteError = | DeleteContactNotFound

// =========================
// Normalization
// =========================

let normalizePhone (phone: string) =
    phone |> Seq.filter (fun c -> c <> ' ' && c <> '-') |> Seq.toArray |> String

let private normalizeName (name: string) = Regex.Replace(name.Trim(), @"\s+", " ")

let private normalizeEmail (email: string) = email.Trim().ToLowerInvariant()

// =========================
// Name Validation
// =========================

let private isValidName (name: string) =
    let trimmedName = normalizeName name

    let hasValidLength = trimmedName.Length >= 2 && trimmedName.Length <= 50

    let hasLetters = trimmedName |> Seq.exists Char.IsLetter

    let hasValidCharacters =
        trimmedName
        |> Seq.forall (fun c -> Char.IsLetter c || c = ' ' || c = '-' || c = '\'')

    hasValidLength && hasLetters && hasValidCharacters

// =========================
// Egyptian Phone Validation
// =========================

let private isValidPhone (phone: string) =
    let p = normalizePhone phone

    p.Length = 11
    && (p.StartsWith "010"
        || p.StartsWith "011"
        || p.StartsWith "012"
        || p.StartsWith "015")
    && (p |> Seq.forall Char.IsDigit)

// =========================
// Email Validation
// =========================

let private isValidEmail (email: string) =
    let e = normalizeEmail email

    if String.IsNullOrWhiteSpace e || e.Length > 254 then
        false
    else
        let pattern =
            @"^[A-Za-z0-9.!#$%&'*+/=?^_`{|}~-]+@[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?(?:\.[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?)+$"

        Regex.IsMatch(e, pattern) && not (e.Contains(".."))

// =========================
// ID Generation
// =========================

let private nextId (book: ContactBook) =
    if Map.isEmpty book then
        1
    else
        (book |> Map.keys |> Seq.max) + 1

// =========================
// Contact Validation
// =========================

let private validate (excludeId: int option) (book: ContactBook) (name: string) (phone: string) (email: string) =

    let name = normalizeName name
    let phone = normalizePhone phone
    let email = normalizeEmail email

    let isDuplicatePhone p =
        book
        |> Map.exists (fun id c -> Some id <> excludeId && normalizePhone c.Phone = p)

    match name, phone, email with
    | n, _, _ when String.IsNullOrWhiteSpace n -> Error EmptyName

    | n, _, _ when not (isValidName n) -> Error InvalidName

    | _, p, _ when not (isValidPhone p) -> Error InvalidPhone

    | _, p, _ when isDuplicatePhone p -> Error DuplicatePhone

    | _, _, e when not (isValidEmail e) -> Error InvalidEmail

    | n, p, e -> Ok(n, p, e)

// =========================
// Add Contact
// =========================

let addContact
    (book: ContactBook)
    (name: string)
    (phone: string)
    (email: string)
    : Result<ContactBook * Contact, AddError> =

    validate None book name phone email
    |> Result.map (fun (n, p, e) ->
        let contact =
            {
                Id = nextId book
                Name = n
                Phone = p
                Email = e
            }

        Map.add contact.Id contact book, contact)

// =========================
// Update Contact
// =========================

let updateContact
    (book: ContactBook)
    (id: int)
    (name: string)
    (phone: string)
    (email: string)
    : Result<ContactBook * Contact, UpdateError> =

    if not (Map.containsKey id book) then
        Error ContactNotFound
    else
        validate (Some id) book name phone email
        |> Result.mapError UpdateValidationError
        |> Result.map (fun (n, p, e) ->
            let updated =
                {
                    Id = id
                    Name = n
                    Phone = p
                    Email = e
                }

            Map.add id updated book, updated)

// =========================
// Delete Contact
// =========================

let deleteContact (book: ContactBook) (id: int) : Result<ContactBook, DeleteError> =

    if Map.containsKey id book then
        Ok(Map.remove id book)
    else
        Error DeleteContactNotFound

// =========================
// Get All Contacts
// =========================

let allContacts (book: ContactBook) = book |> Map.toList |> List.map snd

// =========================
// Search
// =========================

type SearchBy =
    | ByName
    | ByPhone

let private containsIgnoreCase (text: string) (query: string) =
    text.Contains(query, StringComparison.OrdinalIgnoreCase)

let searchByName (query: string) (book: ContactBook) =
    book
    |> allContacts
    |> List.filter (fun c -> containsIgnoreCase c.Name (query.Trim()))

let searchByPhone (query: string) (book: ContactBook) =
    let q = normalizePhone query

    book
    |> allContacts
    |> List.filter (fun c -> (normalizePhone c.Phone).Contains q)

let search (by: SearchBy) (query: string) (book: ContactBook) =
    if String.IsNullOrWhiteSpace query then
        allContacts book
    else
        let searcher =
            match by with
            | ByName -> searchByName
            | ByPhone -> searchByPhone

        searcher query book
