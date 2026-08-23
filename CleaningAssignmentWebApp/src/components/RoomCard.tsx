import type { RoomAssignment } from "@/types";

interface RoomCardProps {
  roomAssignment: RoomAssignment;
}

const assignmentStyles: Record<string, string> = {
  kitchen: "border-l-teal-600 bg-teal-50 text-teal-900 ring-teal-100",
  bathroom: "border-l-sky-600 bg-sky-50 text-sky-900 ring-sky-100",
  "common-area": "border-l-amber-600 bg-amber-50 text-amber-950 ring-amber-100"
};

export function RoomCard({ roomAssignment }: RoomCardProps) {
  const { room, assignment } = roomAssignment;
  const assignmentStyle =
    assignmentStyles[assignment.id] ??
    "border-l-gray-600 bg-gray-50 text-gray-950 ring-gray-100";

  return (
    <article
      className={`rounded border border-l-4 border-gray-200 bg-white p-5 shadow-sm ${assignmentStyle}`}
    >
      <div className="space-y-5">
        <div className="flex items-start justify-between gap-3">
          <div>
            <p className="text-xs font-semibold uppercase text-gray-500">
              Room
            </p>
            <h2 className="mt-1 text-xl font-semibold text-gray-950">
              {room.name}
            </h2>
          </div>
          <div className="rounded-full bg-white px-3 py-1 text-xs font-medium text-gray-600 ring-1 ring-inset ring-gray-200">
            {room.people.length} people
          </div>
        </div>

        <div className="rounded bg-white p-4 ring-1 ring-inset">
          <p className="text-xs font-semibold uppercase opacity-75">
            Assignment
          </p>
          <p className="mt-2 text-2xl font-bold leading-tight">
            {assignment.name}
          </p>
          <p className="mt-3 text-sm leading-6 text-gray-700">
            {assignment.description}
          </p>
        </div>

        <div>
          <p className="text-xs font-semibold uppercase text-gray-500">
            Assigned to
          </p>
          <ul className="mt-2 flex flex-wrap gap-2">
            {room.people.map((person) => (
              <li
                className="rounded-full bg-gray-100 px-3 py-1 text-sm font-medium text-gray-700"
                key={person.email}
              >
                {person.name}
              </li>
            ))}
          </ul>
        </div>
      </div>
    </article>
  );
}
