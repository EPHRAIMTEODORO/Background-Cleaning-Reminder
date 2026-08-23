import { ROTATION_START } from "@/config/rotation";
import type { CleaningAssignment, Room, RoomAssignment } from "@/types";
import type { AssignmentStrategy } from "./AssignmentStrategy";

export class RoundRobinAssignmentStrategy implements AssignmentStrategy {
  generateAssignments(
    rooms: Room[],
    assignments: CleaningAssignment[],
    date: Date
  ): RoomAssignment[] {
    if (assignments.length === 0) {
      throw new Error("No cleaning assignments configured.");
    }

    const monthOffset = this.getMonthOffset(date);

    return rooms.map((room, roomIndex) => {
      const rawAssignmentIndex = roomIndex + monthOffset;
      const assignmentIndex =
        ((rawAssignmentIndex % assignments.length) + assignments.length) %
        assignments.length;

      return {
        room,
        assignment: assignments[assignmentIndex]
      };
    });
  }

  private getMonthOffset(date: Date): number {
    const startMonthIndex = ROTATION_START.month - 1;
    const targetMonthIndex = date.getMonth();

    return (
      (date.getFullYear() - ROTATION_START.year) * 12 +
      targetMonthIndex -
      startMonthIndex
    );
  }
}
