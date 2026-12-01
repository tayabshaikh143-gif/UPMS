export type Role = 'Admin' | 'Passenger' | 'Staff' | 'Vendor'

export type AuthUser = {
  id: string
  email: string
  fullName: string
  roles: Role[]
}

export type AuthResponse = {
  token: string
  userId: string
  email: string
  fullName: string
  roles: Role[]
}

export type RouteDto = {
  id: string
  code: string
  name: string
  active: boolean
  stopCount: number
}

export type RouteStopDto = {
  id: string
  stopId: string
  stopName: string
  sequence: number
  offsetMinutes: number
}

export type RouteDetailDto = {
  id: string
  code: string
  name: string
  active: boolean
  stops: RouteStopDto[]
}

export type StopDto = {
  id: string
  name: string
  latitude: number
  longitude: number
}

export type VendorDto = {
  id: string
  name: string
  status: number
  busCount: number
  userId: string | null
  contact: string | null
  monthlySubscription: number
  subscriptionStatus: number
}

export type VendorProfileDto = {
  id: string
  name: string
  status: number
  contact: string | null
  monthlySubscription: number
  subscriptionStatus: number
  busCount: number
  contactPerson: string
  email: string
}

export type VendorTripDto = {
  id: string
  routeCode: string
  routeName: string
  origin: string
  destination: string
  departureAt: string
  fare: number
  status: number
  busRegistration: string | null
  capacity: number
  bookedCount: number
  remainingSeats: number
}

export type VendorSettlementDto = {
  id: string
  vendorId: string
  period: string
  grossFares: number
  subscriptionDue: number
  status: number
  paidAt: string | null
  createdAt: string
}

export type ReportSummaryDto = {
  from: string
  to: string
  trips: number
  cancelledTrips: number
  completedTrips: number
  capacity: number
  seatsSold: number
  occupancy: number
  bookings: number
  boarded: number
  cancelledBookings: number
  noShows: number
  offlineTickets: number
  incidents: number
  grossFares: number
  refunds: number
  netFares: number
  offlineRevenue: number
}

export type RouteReportDto = {
  routeId: string
  code: string
  name: string
  trips: number
  capacity: number
  seatsSold: number
  occupancy: number
  grossFares: number
  refunds: number
  netFares: number
}

export type VendorReportDto = {
  vendorId: string
  name: string
  trips: number
  capacity: number
  seatsSold: number
  occupancy: number
  grossFares: number
  refunds: number
  netFares: number
  monthlySubscription: number
  subscriptionStatus: number
}

export type TripReportDto = {
  tripId: string
  routeCode: string
  routeName: string
  departureAt: string
  busRegistration: string | null
  ownership: number
  vendorName: string | null
  status: number
  capacity: number
  seatsSold: number
  occupancy: number
  grossFares: number
  refunds: number
  netFares: number
  bookings: number
  cancelledBookings: number
  noShows: number
  offlineTickets: number
}

export type IncidentDto = {
  id: string
  tripId: string
  routeCode: string
  routeName: string
  origin: string
  destination: string
  departureAt: string
  busRegistration: string | null
  type: number
  description: string
  proposedDelayMinutes: number | null
  status: number
  reportedByName: string
  reportedAt: string
  previousBusRegistration: string | null
  replacementBusRegistration: string | null
  resolvedAt: string | null
  resolutionNotes: string | null
  activePassengers: number
}

export type NotificationDto = {
  id: string
  message: string
  tripId: string | null
  bookingId: string | null
  channel: number
  sentAt: string
  readAt: string | null
}

export type AuditLogDto = {
  id: string
  actorId: string | null
  actorName: string | null
  action: string
  entity: string
  entityId: string | null
  details: string | null
  at: string
}

export type StaffMemberDto = {
  id: string
  userId: string
  fullName: string
  email: string
  phone: string | null
  employeeNo: string
  position: string
  active: boolean
  assignedTrips: number
}

export type StaffTripDto = {
  id: string
  routeCode: string
  routeName: string
  origin: string
  destination: string
  departureAt: string
  fare: number
  status: number
  busRegistration: string | null
  capacity: number
  bookedCount: number
  remainingSeats: number
  boardingStartsAt: string
  boardingOpen: boolean
}

export type StaffPassengerDto = {
  id: string
  source: 'Booking' | 'Offline'
  reference: string
  passengerName: string
  contact: string | null
  method: number
  paymentStatus: number
  status: number
  amount: number
  createdAt: string
  boardedAt: string | null
}

export type StaffTripDetailDto = {
  trip: StaffTripDto
  passengers: StaffPassengerDto[]
}

export type BusDto = {
  id: string
  registration: string
  capacity: number
  ownership: number
  vendorId: string | null
  vendorName: string | null
  active: boolean
}

export type TripDto = {
  id: string
  routeId: string
  routeCode: string
  routeName: string
  origin: string
  destination: string
  departureAt: string
  fare: number
  status: number
  busId: string | null
  busRegistration: string | null
  capacity: number
  bookedCount: number
  remainingSeats: number
  stops: RouteStopDto[]
  cancelledAt: string | null
  cancellationReason: string | null
}

export type BookingDto = {
  id: string
  reference: string
  tripId: string
  routeCode: string
  routeName: string
  origin: string
  destination: string
  departureAt: string
  busRegistration: string | null
  amount: number
  status: number
  method: number
  paymentStatus: number
  createdAt: string
  cancelledAt: string | null
  passengerName: string
  passengerEmail: string
}
