type Contact = {
    Name: string
    PhoneNumber: string
    Email: string
}

type ContactBook = Map<string, Contact>

// Deletes the contact whose email (the Map key) matches.
// Returns the new book; the original book is never modified (immutable).
// If no contact has that email, the book is returned unchanged.
let deleteContact (email: string) (contacts: ContactBook) : ContactBook =
    Map.remove email contacts

// Same idea, but tells the caller whether something was actually deleted.
let tryDeleteContact (email: string) (contacts: ContactBook) : Result<ContactBook, string> =
    match Map.containsKey email contacts with
    | true -> Ok (Map.remove email contacts)
    | false -> Error "Contact not found"