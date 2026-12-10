module Domain

type Contact =
    { Id: int
      Name: string
      Phone: string
      Email: string }

type ContactBook = Map<int, Contact>