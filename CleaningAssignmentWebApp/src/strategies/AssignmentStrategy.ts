import type { CleaningAssignment, Room, RoomAssignment } from "@/types";

export interface AssignmentStrategy {
  generateAssignments(
    rooms: Room[],
    assignments: CleaningAssignment[],
    date: Date
  ): RoomAssignment[];
}
