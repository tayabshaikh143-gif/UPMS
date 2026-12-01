import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { Empty, Field, Input, Loading, PageHeader, Select, Table, Td, Th } from '../components/ui'
import { api } from '../lib/api'
import { formatDateTime } from '../lib/format'
import type { AuditLogDto } from '../lib/types'

const pageSizes = ['100', '200', '500']

export function AuditLogPage() {
  const [take, setTake] = useState('200')
  const [search, setSearch] = useState('')

  const logs = useQuery({
    queryKey: ['audit', take],
    queryFn: () => api.get<AuditLogDto[]>(`/api/audit?take=${take}`),
  })

  const term = search.trim().toLowerCase()
  const rows = (logs.data ?? []).filter((log) => {
    if (!term) return true
    return [log.actorName, log.action, log.entity, log.details]
      .filter(Boolean)
      .some((value) => value!.toLowerCase().includes(term))
  })

  return (
    <>
      <PageHeader
        title="Audit log"
        subtitle="Actions recorded by the API: bookings, payments, boarding, staff and trips."
      />

      <div className="mb-4 flex flex-wrap items-end gap-3">
        <div className="min-w-64 flex-1">
          <Field label="Search">
            <Input
              value={search}
              onChange={(event) => setSearch(event.target.value)}
              placeholder="Action, entity, person or detail"
            />
          </Field>
        </div>
        <div className="w-32">
          <Field label="Rows">
            <Select value={take} onChange={(event) => setTake(event.target.value)}>
              {pageSizes.map((size) => (
                <option key={size} value={size}>
                  {size}
                </option>
              ))}
            </Select>
          </Field>
        </div>
      </div>

      {logs.isLoading ? (
        <Loading />
      ) : rows.length === 0 && !term ? (
        <Empty>No activity recorded yet.</Empty>
      ) : rows.length === 0 ? (
        <Empty>No entries match “{search}”.</Empty>
      ) : (
        <Table>
          <thead>
            <tr>
              <Th>When</Th>
              <Th>Actor</Th>
              <Th>Action</Th>
              <Th>Entity</Th>
              <Th>Details</Th>
            </tr>
          </thead>
          <tbody>
            {rows.map((log) => (
              <tr key={log.id} className="border-b border-line last:border-0">
                <Td className="whitespace-nowrap text-xs text-muted">{formatDateTime(log.at)}</Td>
                <Td className="whitespace-nowrap">{log.actorName ?? 'System'}</Td>
                <Td className="whitespace-nowrap font-medium">{log.action}</Td>
                <Td className="whitespace-nowrap text-muted">{log.entity}</Td>
                <Td>
                  <span className="block max-w-md truncate" title={log.details ?? undefined}>
                    {log.details ?? '—'}
                  </span>
                </Td>
              </tr>
            ))}
          </tbody>
        </Table>
      )}
    </>
  )
}
