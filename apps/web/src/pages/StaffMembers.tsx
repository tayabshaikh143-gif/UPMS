import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Pencil, Plus, UserCheck, UserX } from 'lucide-react'
import { useState } from 'react'
import { api } from '../lib/api'
import type { StaffMemberDto } from '../lib/types'
import {
  Badge,
  Button,
  Card,
  Field,
  Input,
  Loading,
  PageHeader,
  Table,
  Td,
  Th,
} from '../components/ui'

const positionSuggestions = ['Boarding Staff', 'Driver', 'Operations', 'Ticket Clerk']

export function StaffMembersPage() {
  const queryClient = useQueryClient()
  const [open, setOpen] = useState(false)
  const [editingId, setEditingId] = useState<string | null>(null)
  const [fullName, setFullName] = useState('')
  const [email, setEmail] = useState('')
  const [phone, setPhone] = useState('')
  const [employeeNo, setEmployeeNo] = useState('')
  const [position, setPosition] = useState('Boarding Staff')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')

  const staff = useQuery({
    queryKey: ['staff-members'],
    queryFn: () => api.get<StaffMemberDto[]>('/api/staff-members'),
  })

  function resetForm() {
    setEditingId(null)
    setFullName('')
    setEmail('')
    setPhone('')
    setEmployeeNo('')
    setPosition('Boarding Staff')
    setPassword('')
    setError('')
    setOpen(false)
  }

  function startCreate() {
    resetForm()
    setNotice('')
    setOpen(true)
  }

  function startEdit(member: StaffMemberDto) {
    setEditingId(member.id)
    setFullName(member.fullName)
    setEmail(member.email)
    setPhone(member.phone ?? '')
    setEmployeeNo(member.employeeNo)
    setPosition(member.position)
    setPassword('')
    setError('')
    setNotice('')
    setOpen(true)
  }

  const save = useMutation({
    mutationFn: async () => {
      const body = {
        fullName,
        email,
        phone: phone || null,
        employeeNo: employeeNo || null,
        position,
      }
      if (editingId) {
        await api.put<void>(`/api/staff-members/${editingId}`, body)
      } else {
        await api.post<StaffMemberDto>('/api/staff-members', { ...body, password })
      }
    },
    onSuccess: async () => {
      const created = !editingId
      const name = fullName
      resetForm()
      setNotice(
        created
          ? `Staff account created for ${name}. Share the initial password with them.`
          : `${name}'s details updated.`,
      )
      await queryClient.invalidateQueries({ queryKey: ['staff-members'] })
    },
    onError: (err) => setError(err instanceof Error ? err.message : 'Could not save staff member'),
  })

  const toggle = useMutation({
    mutationFn: async ({ member, active }: { member: StaffMemberDto; active: boolean }) => {
      await api.post<void>(`/api/staff-members/${member.id}/status`, { active })
    },
    onSuccess: async (_result, variables) => {
      setError('')
      setNotice(
        `${variables.member.fullName} ${variables.active ? 'activated' : 'deactivated'}.`,
      )
      await queryClient.invalidateQueries({ queryKey: ['staff-members'] })
    },
    onError: (err) => setError(err instanceof Error ? err.message : 'Could not update staff member'),
  })

  return (
    <>
      <PageHeader
        title="Staff"
        subtitle="University staff accounts that sign in to the boarding console."
        action={
          <Button onClick={() => (open && !editingId ? resetForm() : startCreate())}>
            <Plus className="size-4" />
            Add staff
          </Button>
        }
      />

      {open && (
        <Card className="mb-5">
          <div className="mb-4 flex items-center justify-between">
            <h2 className="text-sm font-semibold text-ink">
              {editingId ? 'Edit staff member' : 'New staff member'}
            </h2>
            <Button type="button" variant="ghost" onClick={resetForm}>
              Cancel
            </Button>
          </div>
          <form
            className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3"
            onSubmit={(event) => {
              event.preventDefault()
              setError('')
              setNotice('')
              save.mutate()
            }}
          >
            <Field label="Full name">
              <Input
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                placeholder="Sana Memon"
                required
              />
            </Field>
            <Field label="Email">
              <Input
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="sana.memon@upms.local"
                required
              />
            </Field>
            <Field label="Phone">
              <Input value={phone} onChange={(e) => setPhone(e.target.value)} placeholder="0300 1234567" />
            </Field>
            <Field label="Employee no">
              <Input
                value={employeeNo}
                onChange={(e) => setEmployeeNo(e.target.value)}
                placeholder="Leave blank to auto-number"
                maxLength={40}
              />
            </Field>
            <Field label="Position">
              <Input
                value={position}
                onChange={(e) => setPosition(e.target.value)}
                list="staff-positions"
                required
              />
              <datalist id="staff-positions">
                {positionSuggestions.map((label) => (
                  <option key={label} value={label} />
                ))}
              </datalist>
            </Field>
            {!editingId && (
              <Field label="Initial password">
                <Input
                  type="password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  placeholder="At least 8 characters"
                  minLength={8}
                  autoComplete="new-password"
                  required
                />
              </Field>
            )}
            <div className="flex items-end gap-2 sm:col-span-2 lg:col-span-3">
              <Button type="submit" disabled={save.isPending}>
                {save.isPending ? 'Saving…' : editingId ? 'Update staff member' : 'Create staff account'}
              </Button>
            </div>
          </form>
        </Card>
      )}

      {error && <p className="mb-3 text-sm text-danger">{error}</p>}
      {notice && <p className="mb-3 text-sm text-accent">{notice}</p>}

      {staff.isLoading ? (
        <Loading />
      ) : (
        <Table>
          <thead>
            <tr>
              <Th>Staff</Th>
              <Th>Employee no</Th>
              <Th>Position</Th>
              <Th>Phone</Th>
              <Th>Status</Th>
              <Th> </Th>
            </tr>
          </thead>
          <tbody>
            {(staff.data ?? []).map((member) => (
              <tr key={member.id} className="border-b border-line last:border-0">
                <Td>
                  <div className="font-medium">{member.fullName}</div>
                  <div className="mt-0.5 text-xs text-muted">{member.email}</div>
                </Td>
                <Td className="font-mono text-xs">{member.employeeNo}</Td>
                <Td>{member.position}</Td>
                <Td>{member.phone ?? '—'}</Td>
                <Td>
                  <Badge tone={member.active ? 'success' : 'danger'}>
                    {member.active ? 'Active' : 'Inactive'}
                  </Badge>
                </Td>
                <Td>
                  <div className="flex items-center justify-end gap-1">
                    <Button
                      variant="ghost"
                      onClick={() => startEdit(member)}
                      aria-label={`Edit ${member.fullName}`}
                    >
                      <Pencil className="size-4" />
                    </Button>
                    <Button
                      variant="ghost"
                      disabled={toggle.isPending}
                      onClick={() => {
                        if (
                          member.active &&
                          !window.confirm(
                            `Deactivate ${member.fullName}? They will not be able to sign in or use the boarding console.`,
                          )
                        ) {
                          return
                        }
                        toggle.mutate({ member, active: !member.active })
                      }}
                      aria-label={
                        member.active ? `Deactivate ${member.fullName}` : `Activate ${member.fullName}`
                      }
                    >
                      {member.active ? <UserX className="size-4" /> : <UserCheck className="size-4" />}
                    </Button>
                  </div>
                </Td>
              </tr>
            ))}
          </tbody>
        </Table>
      )}
    </>
  )
}
