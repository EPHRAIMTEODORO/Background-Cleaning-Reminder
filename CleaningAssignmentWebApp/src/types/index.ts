export interface Person {
  name: string;
  email: string;
}

export interface Room {
  id: string;
  name: string;
  people: Person[];
}

export interface CleaningAssignment {
  id: string;
  name: string;
  description: string;
}

export interface RoomAssignment {
  room: Room;
  assignment: CleaningAssignment;
}

export interface EmailSendResult {
  successful: number;
  failed: number;
}
