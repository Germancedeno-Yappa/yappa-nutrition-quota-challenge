import axios from 'axios'

const api = axios.create({ baseURL: 'http://localhost:5000' })

export function mensajeDeError(error) {
  if (!error?.response) return 'No se pudo conectar con el servidor.'

  const data = error.response.data
  if (data && typeof data.mensaje === 'string' && data.mensaje.trim()) return data.mensaje
  if (typeof data === 'string' && data.trim()) return data
  if (data?.title) return data.title
  if (error.response.status === 404) return 'No se encontró el recurso solicitado.'
  return 'Error al procesar la solicitud.'
}

api.interceptors.response.use(
  (response) => response,
  (error) => {
    window.alert(mensajeDeError(error))
    return Promise.reject(error)
  }
)

export const consultasApi = {
  getAll:             ()          => api.get('/consultas'),
  getById:            (id)        => api.get(`/consultas/${id}`),
  create:             (data)      => api.post('/consultas', data),
  cancelar:           (id)        => api.post(`/consultas/${id}/cancelar`),
  marcarInasistencia: (id)        => api.post(`/consultas/${id}/inasistencia`),
  registrarAtencion:  (id)        => api.post(`/consultas/${id}/atencion`),
  actualizarEstado:   (id, data)  => api.put(`/consultas/${id}/estado`, data)
}

export const afiliadosApi = {
  getAll:  ()          => api.get('/afiliados'),
  getById: (id)        => api.get(`/afiliados/${id}`),
  create:  (data)      => api.post('/afiliados', data),
  update:  (id, data)  => api.put(`/afiliados/${id}`, data),
  delete:  (id)        => api.delete(`/afiliados/${id}`)
}

export const profesionalesApi = {
  getAll: () => api.get('/profesionales')
}

export const sedesApi = {
  getAll: () => api.get('/sedes')
}
