import type { Room } from "@/types";

export const rooms: Room[] = [
  {
    id: "room-a",
    name: "Room A",
    people: [
      {
        name: "John",
        email: "john@example.com"
      },
      {
        name: "Mary",
        email: "mary@example.com"
      }
    ]
  },
  {
    id: "room-b",
    name: "Room B",
    people: [
      {
        name: "Peter",
        email: "peter@example.com"
      },
      {
        name: "Sarah",
        email: "sarah@example.com"
      }
    ]
  },
  {
    id: "room-c",
    name: "Room C",
    people: [
      {
        name: "James",
        email: "james@example.com"
      },
      {
        name: "Anna",
        email: "anna@example.com"
      }
    ]
  }
];
