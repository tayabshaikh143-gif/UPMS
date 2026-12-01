import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { AlertTriangle, BusFront, CheckCircle2, Clock, XCircle } from 'lucide-react'
import { useState } from 'react'
import { api } from '../lib/api'
import { formatDateTime } from '../lib/format'
import type { BusDto, IncidentDto } from '../lib/types'
import {
  Badge,
  Button,
  Card,
  Empty,
  Field,
  Input,
  Loading,
  PageHeader,
  Select,
} from '../components/ui'

const typeLabels = ['Delay', 'Breakdown']
const statusLabels = ['Open', 'Resolved', 'Cancelled']

function typeTone(type: number) {
  return type === 1 ? ('danger' as const) : ('warning' as const)
}

function statusTone(status: number) {
  if (status === 0) return 'neutral' as const
  if (status === 1) return 'success' as const
  return 'danger' as const
}

export function IncidentsPage() {
  const queryClient = useQueryClient()
  const [showResolved, setShowResolved] = useState(false)
  const [delayMinutes, setDelayMinutes] = useState<Record<string, string>>({})
  const [busPick, setBusPick] = useState<Record<string, string>>({})
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')

  const incidents = useQuery({
    queryKey: ['incidents', showResolved],
    queryFn: () => api.get<IncidentDto[]>(`/api/incidents?includeResolved=${showResolved}`),
    refetchInterval: 30_000,
  })
  const buses = useQuery({
    queryKey: ['buses'],
    queryFn: () => api.get<BusDto[]>('/api/buses'),
  })

  const activeBuses = (buses.data ?? []).filter((bus) => bus.active)

  async function refresh() {
    await Promise.all([
      queryClient.invalidateQueries({ queryKey: ['incidents'] }),
      queryClient.invalidateQueries({ queryKey: ['trips'] }),
    ])
  }

  function handleError(err: unknown, fallback: string) {
    setNotice('')
    setError(err instanceof Error ? err.message : fallback)
  }

  const applyDelay = useMutation({
    mutationFn: ({ incident, minutes }: { incident: IncidentDto; minutes: number }) =>
      api.post<void>(`/api/incidents/${incident.id}/delay`, { minutes }),
    onSuccess: async () => {
      setError('')
      setNotice('Delay applied. Affected passengers were notified.')
      await refresh()
    },
    onError: (err) => handleError(err, 'Could not apply the delay'),
  })

  const assignBus = useMutation({
    mutationFn: ({ incident, busId }: { incident: IncidentDto; busId: string }) =>
      api.post<void>(`/api/incidents/${incident.id}/replacement`, { busId }),
    onSuccess: async () => {
      setError('')
      setNotice('Replacement bus assigned. Bookings were kept on the same trip.')
      await refresh()
    },
    onError: (err) => handleError(err, 'Could not assign the replacement bus'),
  })

  const cancelTrip = useMutation({
    mutationFn: ({ incident, reason }: { incident: IncidentDto; reason: string }) =>
      api.post<void>(`/api/incidents/${incident.id}/cancel-trip`, { reason }),
    onSuccess: async () => {
      setError('')
      setNotice('Trip cancelled. Passengers were refunded and notified.')
      await refresh()
    },
    onError: (err) => handleError(err, 'Could not cancel the trip'),
  })

  const resolve = useMutation({
    mutationFn: ({ incident, notes }: { incident: IncidentDto; notes: string }) =>
      api.post<void>(`/api/incidents/${incident.id}/resolve`, { notes }),
    onSuccess: async () => {
      setError('')
      setNotice('Incident resolved.')
      await refresh()
    },
    onError: (err) => handleError(err, 'Could not resolve the incident'),
  })

  const rows = incidents.data ?? []

  return (
    <>
      <PageHeader
        title="Incidents"
        subtitle="Delays and breakdowns reported by staff. Assign a replacement bus or cancel the trip."
        action={
          <Button variant="secondary" onClick={() => setShowResolved((value) => !value)}>
            {showResolved ? 'Show open only' : 'Show resolved too'}
          </Button>
        }
      />

      {(error || notice) && (
        <div className="mb-4 space-y-1">
          {error && <p className="text-sm text-danger">{error}</p>}
          {notice && <p className="text-sm text-accent">{notice}</p>}
        </div>
      )}

      {incidents.isLoading ? (
        <Loading />
      ) : rows.length === 0 ? (
        <Empty>
          {showResolved
            ? 'No incidents have been reported yet.'
            : 'No open incidents. Staff can report a delay or breakdown from the boarding console.'}
        </Empty>
      ) : (
        <div className="space-y-4">
          {rows.map((incident) => {
            const minutes = delayMinutes[incident.id] ?? String(incident.proposedDelayMinutes ?? 15)
            const selectedBus = busPick[incident.id] ?? ''
            const open = incident.status === 0

            return (
              <Card key={incident.id}>
                <div className="flex flex-wrap items-start justify-between gap-3">
                  <div className="min-w-0">
                    <div className="flex flex-wrap items-center gap-2">
                      <Badge tone={typeTone(incident.type)}>
                        <AlertTriangle className="mr-1 size-3" />
                        {typeLabels[incident.type] ?? 'Incident'}
                      </Badge>
                      <Badge tone={statusTone(incident.status)}>
                        {statusLabels[incident.status] ?? 'Unknown'}
                      </Badge>
                      <span className="text-xs text-muted">
                        {formatDateTime(incident.reportedAt)} · {incident.reportedByName}
                      </span>
                    </div>

                    <h2 className="mt-2 text-base font-semibold text-ink">
                      {incident.routeCode} · {incident.routeName}
                    </h2>
                    <p className="mt-0.5 text-sm text-muted">
                      {incident.origin} → {incident.destination}
                    </p>
                    <p className="mt-1 text-sm text-ink">
                      {formatDateTime(incident.departureAt)} ·{' '}
                      {incident.busRegistration ?? 'No bus'} · {incident.activePassengers} passenger
                      {incident.activePassengers === 1 ? '' : 's'}
                    </p>
                    <p className="mt-2 text-sm text-ink">{incident.description}</p>

                    {!open && (
                      <p className="mt-2 text-xs text-muted">
                        {incident.resolutionNotes}
                        {incident.replacementBusRegistration && (
                          <>
                            {' '}
                            · Bus {incident.previousBusRegistration ?? '—'} →{' '}
                            {incident.replacementBusRegistration}
                          </>
                        )}
                      </p>
                    )}
                  </div>
                </div>

                {open && (
                  <div className="mt-4 flex flex-wrap items-end gap-3 border-t border-line pt-4">
                    {incident.type === 0 && (
                      <>
                        <div className="w-28">
                          <Field label="Delay (min)">
                            <Input
                              type="number"
                              min={1}
                              max={600}
                              value={minutes}
                              onChange={(event) =>
                                setDelayMinutes((current) => ({
                                  ...current,
                                  [incident.id]: event.target.value,
                                }))
                              }
                            />
                          </Field>
                        </div>
                        <Button
                          onClick={() =>
                            applyDelay.mutate({ incident, minutes: Number(minutes) })
                          }
                          disabled={applyDelay.isPending}
                        >
                          <Clock className="size-4" />
                          Apply delay
                        </Button>
                      </>
                    )}

                    <div className="w-60">
                      <Field label="Replacement bus">
                        <Select
                          value={selectedBus}
                          onChange={(event) =>
                            setBusPick((current) => ({
                              ...current,
                              [incident.id]: event.target.value,
                            }))
                          }
                        >
                          <option value="">Select a bus…</option>
                          {activeBuses
                            .filter((bus) => bus.registration !== incident.busRegistration)
                            .map((bus) => (
                              <option
                                key={bus.id}
                                value={bus.id}
                                disabled={bus.capacity < incident.activePassengers}
                              >
                                {bus.registration} · {bus.capacity} seats
                                {bus.capacity < incident.activePassengers ? ' · too small' : ''}
                              </option>
                            ))}
                        </Select>
                      </Field>
                    </div>
                    <Button
                      variant="secondary"
                      onClick={() => assignBus.mutate({ incident, busId: selectedBus })}
                      disabled={!selectedBus || assignBus.isPending}
                    >
                      <BusFront className="size-4" />
                      Assign bus
                    </Button>

                    <Button
                      variant="ghost"
                      onClick={() => {
                        const notes = window.prompt('Resolution note (optional)') ?? ''
                        resolve.mutate({ incident, notes })
                      }}
                      disabled={resolve.isPending}
                    >
                      <CheckCircle2 className="size-4" />
                      Resolve
                    </Button>

                    <Button
                      variant="danger"
                      onClick={() => {
                        const reason = window.prompt(
                          'Cancel this trip? Reason shown to passengers:',
                          'Cancelled due to a bus breakdown.',
                        )
                        if (!reason) return
                        cancelTrip.mutate({ incident, reason })
                      }}
                      disabled={cancelTrip.isPending}
                    >
                      <XCircle className="size-4" />
                      Cancel trip
                    </Button>
                  </div>
                )}
              </Card>
            )
          })}
        </div>
      )}
    </>
  )
}
