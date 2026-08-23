import { assignments } from "@/config/assignments";
import { rooms } from "@/config/rooms";
import { RoundRobinAssignmentStrategy } from "@/strategies/RoundRobinAssignmentStrategy";
import type { AssignmentStrategy } from "@/strategies/AssignmentStrategy";
import type { RoomAssignment } from "@/types";

export class AssignmentService {
  constructor(
    private readonly strategy: AssignmentStrategy =
      new RoundRobinAssignmentStrategy()
  ) {}

  getAssignments(date: Date): RoomAssignment[] {
    return this.strategy.generateAssignments(rooms, assignments, date);
  }
}
