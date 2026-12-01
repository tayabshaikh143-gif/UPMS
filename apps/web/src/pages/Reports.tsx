import { useQuery } from '@tanstack/react-query'
import {
  AlertTriangle,
  BusFront,
  CalendarDays,
  Download,
  Percent,
  Receipt,
  RotateCcw,
  Ticket,
  TrendingUp,
  Wallet,
} from 'lucide-react'
import { useState } from 'react'
import { api } from '../lib/api'
import { formatDateTime } from '../lib/format'
import type {
  ReportSummaryDto,
  RouteReportDto,
  TripReportDto,
  VendorReportDto,
} from '../lib/types'
import {
  Badge,
  Button,
  Card,
  Empty,
  Field,
  Input,
  Loading,
  PageHeader,
  Table,
  Td,
  Th,
} from '../components/ui'

const tripStatus = ['Scheduled', 'Delayed', 'Cancelled', 'Completed']

function isoDate(date: Date) {
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${date.getFullYear()}-${month}-${day}`
}

function thisMonth() {
  const now = new Date()
  return {
    from: isoDate(new Date(now.getFullYear(), now.getMonth(), 1)),
    to: isoDate(new Date(now.getFullYear(), now.getMonth() + 1, 0)),
  }
}

function money(value: number) {
  return `Rs ${value.toFixed(2)}`
}

function csvCell(value: string | number | null) {
  const text = value === null ? '' : String(value)
  return /[",\n]/.test(text) ? `"${text.replaceAll('"', '""')}"` : text
}

export function ReportsPage() {
  const initial = thisMonth()
  const [from, setFrom] = useState(initial.from)
  const [to, setTo] = useState(initial.to)
  const [error, setError] = useState('')

  const range = `from=${from}&to=${to}`

  const summary = useQuery({
    queryKey: ['reports', 'summary', from, to],
    queryFn: () => api.get<ReportSummaryDto>(`/api/reports/summary?${range}`),
  })
  const routes = useQuery({
    queryKey: ['reports', 'routes', from, to],
    queryFn: () => api.get<RouteReportDto[]>(`/api/reports/routes?${range}`),
  })
  const vendors = useQuery({
    queryKey: ['reports', 'vendors', from, to],
    queryFn: () => api.get<VendorReportDto[]>(`/api/reports/vendors?${range}`),
  })
  const trips = useQuery({
    queryKey: ['reports', 'trips', from, to],
    queryFn: () => api.get<TripReportDto[]>(`/api/reports/trips?${range}`),
  })

  const totals = summary.data
  const rows = trips.data ?? []

  function exportCsv() {
    if (!rows.length) {
      setError('There are no trips in this period to export.')
      return
    }

    const header = [
      'Departure',
      'Route',
      'Route name',
      'Bus',
      'Owner',
      'Status',
      'Capacity',
      'Seats sold',
      'Occupancy %',
      'Gross fares',
      'Refunds',
      'Net fares',
      'Bookings',
      'Cancelled',
      'No-shows',
      'Offline tickets',
    ]

    const lines = rows.map((trip) =>
      [
        formatDateTime(trip.departureAt),
        trip.routeCode,
        trip.routeName,
        trip.busRegistration ?? '',
        trip.ownership === 1 ? trip.vendorName ?? 'Vendor' : 'University',
        tripStatus[trip.status] ?? 'Unknown',
        trip.capacity,
        trip.seatsSold,
        trip.occupancy,
        trip.grossFares.toFixed(2),
        trip.refunds.toFixed(2),
        trip.netFares.toFixed(2),
        trip.bookings,
        trip.cancelledBookings,
        trip.noShows,
        trip.offlineTickets,
      ]
        .map(csvCell)
        .join(','),
    )

    const blob = new Blob([[header.join(','), ...lines].join('\n')], {
      type: 'text/csv;charset=utf-8;',
    })
    const url = URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = `upms-trips-${from}-to-${to}.csv`
    link.click()
    URL.revokeObjectURL(url)
    setError('')
  }

  const invalidRange = Boolean(from && to && from > to)
  const cards = totals
    ? [
        {
          label: 'Trips',
          value: String(totals.trips),
          note: `${totals.cancelledTrips} cancelled · ${totals.completedTrips} completed`,
          icon: CalendarDays,
        },
        {
          label: 'Seats sold',
          value: String(totals.seatsSold),
          note: `of ${totals.capacity} seats`,
          icon: Ticket,
        },
        {
          label: 'Occupancy',
          value: `${totals.occupancy}%`,
          note: `${totals.bookings} bookings`,
          icon: Percent,
        },
        {
          label: 'Offline tickets',
          value: String(totals.offlineTickets),
          note: money(totals.offlineRevenue),
          icon: Receipt,
        },
        {
          label: 'Gross fares',
          value: money(totals.grossFares),
          note: `${totals.boarded} boarded`,
          icon: Wallet,
        },
        {
          label: 'Refunds',
          value: money(totals.refunds),
          note: `${totals.cancelledBookings} cancelled · ${totals.noShows} no-shows`,
          icon: RotateCcw,
        },
        {
          label: 'Net fares',
          value: money(totals.netFares),
          note: 'gross minus refunds',
          icon: TrendingUp,
        },
        {
          label: 'Incidents',
          value: String(totals.incidents),
          note: 'reported in this period',
          icon: AlertTriangle,
        },
      ]
    : []

  return (
    <>
      <PageHeader
        title="Reports"
        subtitle="Trips, occupancy, bookings, cancellations, offline sales and payment totals for a period."
        action={
          <Button variant="secondary" onClick={exportCsv}>
            <Download className="size-4" />
            Export CSV
          </Button>
        }
      />

      <div className="mb-5 flex flex-wrap items-end gap-3">
        <div className="w-44">
          <Field label="From">
            <Input type="date" value={from} max={to} onChange={(event) => setFrom(event.target.value)} />
          </Field>
        </div>
        <div className="w-44">
          <Field label="To">
            <Input type="date" value={to} min={from} onChange={(event) => setTo(event.target.value)} />
          </Field>
        </div>
        <p className="pb-2 text-xs text-muted">Dates use the trip departure day.</p>
      </div>

      {invalidRange && <p className="mb-3 text-sm text-danger">The end date must be after the start date.</p>}
      {error && <p className="mb-3 text-sm text-danger">{error}</p>}

      {summary.isLoading ? (
        <Loading />
      ) : totals ? (
        <>
          <div className="grid grid-cols-2 gap-4 md:grid-cols-4">
            {cards.map(({ label, value, note, icon: Icon }) => (
              <Card key={label}>
                <div className="flex items-center gap-2 text-muted">
                  <Icon className="size-4" />
                  <span className="text-xs font-medium uppercase tracking-wide">{label}</span>
                </div>
                <div className="mt-2 text-2xl font-semibold text-ink">{value}</div>
                <div className="mt-1 text-xs text-muted">{note}</div>
              </Card>
            ))}
          </div>

          <div className="mt-8">
            <h2 className="mb-3 text-lg font-semibold text-ink">By route</h2>
            {(routes.data ?? []).length === 0 ? (
              <Empty>No routes had trips in this period.</Empty>
            ) : (
              <Table>
                <thead>
                  <tr>
                    <Th>Route</Th>
                    <Th>Trips</Th>
                    <Th>Seats sold</Th>
                    <Th>Occupancy</Th>
                    <Th>Gross fares</Th>
                    <Th>Refunds</Th>
                    <Th>Net fares</Th>
                  </tr>
                </thead>
                <tbody>
                  {(routes.data ?? []).map((row) => (
                    <tr key={row.routeId} className="border-b border-line last:border-0">
                      <Td>
                        <div className="font-medium">{row.code}</div>
                        <div className="text-xs text-muted">{row.name}</div>
                      </Td>
                      <Td>{row.trips}</Td>
                      <Td>
                        {row.seatsSold}
                        <span className="text-xs text-muted"> / {row.capacity}</span>
                      </Td>
                      <Td>{row.occupancy}%</Td>
                      <Td>{money(row.grossFares)}</Td>
                      <Td>{money(row.refunds)}</Td>
                      <Td className="font-medium">{money(row.netFares)}</Td>
                    </tr>
                  ))}
                </tbody>
              </Table>
            )}
          </div>

          <div className="mt-8">
            <h2 className="mb-3 text-lg font-semibold text-ink">Vendor fare attribution</h2>
            {(vendors.data ?? []).length === 0 ? (
              <Empty>No vendor-operated trips in this period. University-owned fares appear in the totals above.</Empty>
            ) : (
              <Table>
                <thead>
                  <tr>
                    <Th>Vendor</Th>
                    <Th>Trips</Th>
                    <Th>Seats sold</Th>
                    <Th>Gross fares</Th>
                    <Th>Refunds</Th>
                    <Th>Net fares</Th>
                    <Th>Monthly subscription</Th>
                    <Th>Status</Th>
                  </tr>
                </thead>
                <tbody>
                  {(vendors.data ?? []).map((row) => (
                    <tr key={row.vendorId} className="border-b border-line last:border-0">
                      <Td className="font-medium">{row.name}</Td>
                      <Td>{row.trips}</Td>
                      <Td>
                        {row.seatsSold}
                        <span className="text-xs text-muted"> / {row.capacity}</span>
                      </Td>
                      <Td>{money(row.grossFares)}</Td>
                      <Td>{money(row.refunds)}</Td>
                      <Td className="font-medium">{money(row.netFares)}</Td>
                      <Td>{money(row.monthlySubscription)}</Td>
                      <Td>
                        <Badge tone={row.subscriptionStatus === 1 ? 'success' : 'warning'}>
                          {row.subscriptionStatus === 1 ? 'Paid' : 'Pending'}
                        </Badge>
                      </Td>
                    </tr>
                  ))}
                </tbody>
              </Table>
            )}
          </div>

          <div className="mt-8">
            <div className="mb-3 flex items-center justify-between">
              <h2 className="text-lg font-semibold text-ink">Trips</h2>
              <span className="text-xs text-muted">{rows.length} trip(s) in this period</span>
            </div>
            {rows.length === 0 ? (
              <Empty>No trips departed in this period.</Empty>
            ) : (
              <Table>
                <thead>
                  <tr>
                    <Th>Departure</Th>
                    <Th>Route</Th>
                    <Th>Bus</Th>
                    <Th>Capacity</Th>
                    <Th>Sold</Th>
                    <Th>Occupancy</Th>
                    <Th>Gross</Th>
                    <Th>Net</Th>
                    <Th>Status</Th>
                  </tr>
                </thead>
                <tbody>
                  {rows.map((trip) => (
                    <tr key={trip.tripId} className="border-b border-line last:border-0">
                      <Td className="whitespace-nowrap">{formatDateTime(trip.departureAt)}</Td>
                      <Td>
                        <div className="font-medium">{trip.routeCode}</div>
                        <div className="text-xs text-muted">
                          {trip.ownership === 1 ? trip.vendorName ?? 'Vendor' : 'University'}
                        </div>
                      </Td>
                      <Td>
                        <span className="inline-flex items-center gap-1.5">
                          <BusFront className="size-3.5 text-muted" />
                          {trip.busRegistration ?? '—'}
                        </span>
                      </Td>
                      <Td>{trip.capacity}</Td>
                      <Td>{trip.seatsSold}</Td>
                      <Td>{trip.occupancy}%</Td>
                      <Td>{money(trip.grossFares)}</Td>
                      <Td className="font-medium">{money(trip.netFares)}</Td>
                      <Td>
                        <Badge
                          tone={
                            trip.status === 2
                              ? 'danger'
                              : trip.status === 3
                                ? 'success'
                                : trip.status === 1
                                  ? 'warning'
                                  : 'neutral'
                          }
                        >
                          {tripStatus[trip.status] ?? 'Unknown'}
                        </Badge>
                      </Td>
                    </tr>
                  ))}
                </tbody>
              </Table>
            )}
          </div>
        </>
      ) : (
        <Empty>No report data. Check the date range.</Empty>
      )}
    </>
  )
}
