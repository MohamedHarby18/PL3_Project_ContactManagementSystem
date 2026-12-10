module ContactService

open System
open Domain


type AddError =
    | EmptyName
    | InvalidPhone
    | InvalidEmail
    | DuplicatePhone

let normalizePhone (phone: string) =
    phone |> Seq.filter (fun c -> c <> ' ' && c <> '-') |> Seq.toArray |> String

let private isValidPhone (phone: string) =
    let p = normalizePhone phone
    let digits = if p.StartsWith "+" then p.Substring 1 else p
    digits.Length >= 7
    && digits.Length <= 15
    && digits |> Seq.forall Char.IsDigit

let private isValidEmail (email: string) =
    match email.Split '@' with
    | [| local; domain |] ->
        local.Length > 0
        && domain.Contains "."
        && not (domain.StartsWith ".")
        && not (domain.EndsWith ".")
    | _ -> false

let private nextId (book: ContactBook) =
    if Map.isEmpty book then 1
    else (book |> Map.keys |> Seq.max) + 1

let private validate (book: ContactBook) (name: string) (phone: string) (email: string) =
    let name, phone, email = name.Trim(), phone.Trim(), email.Trim()

    match name, phone, email with
    | n, _, _ when String.IsNullOrWhiteSpace n -> Error EmptyName
    | _, p, _ when not (isValidPhone p) -> Error InvalidPhone
    | _, _, e when not (isValidEmail e) -> Error InvalidEmail
    | _, p, _ when book |> Map.exists (fun _ c -> normalizePhone c.Phone = normalizePhone p) ->
        Error DuplicatePhone
    | n, p, e -> Ok(n, p, e)

let addContact (book: ContactBook) name phone email : Result<ContactBook * Contact, AddError> =
    validate book name phone email
    |> Result.map (fun (n, p, e) ->
        let contact = { Id = nextId book; Name = n; Phone = p; Email = e }
        Map.add contact.Id contact book, contact)

let allContacts (book: ContactBook) =
    book |> Map.toList |> List.map snd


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