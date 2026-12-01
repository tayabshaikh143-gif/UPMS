import { useMutation, useQueryClient } from '@tanstack/react-query'
import { Check, CheckCheck } from 'lucide-react'
import { useState } from 'react'
import { useNotifications } from '../components/NotificationBell'
import { Button, Card, Empty, Loading, PageHeader, cx } from '../components/ui'
import { api } from '../lib/api'
import { formatDateTime } from '../lib/format'
import type { NotificationDto } from '../lib/types'

const channels = ['In-app', 'Email', 'SMS']

export function NotificationsPage() {
  const queryClient = useQueryClient()
  const { data, isLoading } = useNotifications()
  const [error, setError] = useState('')

  const notifications = data ?? []
  const unread = notifications.filter((notification) => !notification.readAt)

  const markRead = useMutation({
    mutationFn: (notification: NotificationDto) =>
      api.post<void>(`/api/notifications/${notification.id}/read`, {}),
    onSuccess: async () => {
      setError('')
      await queryClient.invalidateQueries({ queryKey: ['notifications'] })
    },
    onError: (err) => setError(err instanceof Error ? err.message : 'Could not update notification'),
  })

  const markAll = useMutation({
    mutationFn: () => api.post<{ updated: number }>('/api/notifications/read-all', {}),
    onSuccess: async () => {
      setError('')
      await queryClient.invalidateQueries({ queryKey: ['notifications'] })
    },
    onError: (err) => setError(err instanceof Error ? err.message : 'Could not update notifications'),
  })

  return (
    <>
      <PageHeader
        title="Notifications"
        subtitle="Trip changes and booking updates sent to your account."
        action={
          unread.length > 0 && (
            <Button onClick={() => markAll.mutate()} disabled={markAll.isPending}>
              <CheckCheck className="size-4" />
              {markAll.isPending ? 'Updating…' : 'Mark all as read'}
            </Button>
          )
        }
      />

      {error && <p className="mb-3 text-sm text-danger">{error}</p>}

      {isLoading ? (
        <Loading />
      ) : notifications.length === 0 ? (
        <Empty>No notifications yet. Trip changes and booking updates will appear here.</Empty>
      ) : (
        <Card className="p-0">
          <ul className="divide-y divide-line">
            {notifications.map((notification) => (
              <li key={notification.id} className="flex flex-wrap items-start justify-between gap-3 px-5 py-4">
                <div className="flex min-w-0 items-start gap-3">
                  <span
                    className={cx(
                      'mt-1.5 size-2 shrink-0 rounded-full',
                      notification.readAt ? 'bg-line' : 'bg-accent',
                    )}
                    aria-hidden
                  />
                  <div className="min-w-0">
                    <p
                      className={cx(
                        'text-sm',
                        notification.readAt ? 'text-muted' : 'font-medium text-ink',
                      )}
                    >
                      {notification.message}
                    </p>
                    <p className="mt-1 text-xs text-muted">
                      {formatDateTime(notification.sentAt)} ·{' '}
                      {channels[notification.channel] ?? 'In-app'}
                    </p>
                  </div>
                </div>
                {!notification.readAt && (
                  <Button
                    variant="ghost"
                    onClick={() => markRead.mutate(notification)}
                    disabled={markRead.isPending}
                    aria-label={`Mark "${notification.message}" as read`}
                  >
                    <Check className="size-4" />
                    Mark read
                  </Button>
                )}
              </li>
            ))}
          </ul>
        </Card>
      )}
    </>
  )
}
