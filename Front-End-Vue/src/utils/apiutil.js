const serverURL = 'https://localhost:7193' // Replace with your actual server port

// EXISTING METHOD: Fetch data from server
const fetcher = async (endpoint) => {
  let payload
  let headers = buildHeaders()
  try {
    let response = await fetch(`${serverURL}/api/${endpoint}`, {
      method: 'GET',
      headers: headers,
    })
    payload = await response.json()
  } catch (err) {
    console.log(err)
    payload = { error: `Error has occured: ${err.message}` }
  }
  return payload
}

// EXISTING METHOD: Post data to server
const poster = async (endpoint, dataToPost) => {
  let payload
  let headers = buildHeaders()
  try {
    let response = await fetch(`${serverURL}/api/${endpoint}`, {
      method: 'POST',
      headers: headers,
      body: JSON.stringify(dataToPost),
    })
    payload = await response.json()
  } catch (error) {
    payload = error
  }
  return payload
}

// EXISTING METHOD: Build headers with authorization
const buildHeaders = () => {
  const myHeaders = new Headers()
  const userString = sessionStorage.getItem('user')
  if (userString) {
    const user = JSON.parse(userString)
    myHeaders.append('Content-Type', 'application/json')
    myHeaders.append('Authorization', 'Bearer ' + user.token)
  } else {
    myHeaders.append('Content-Type', 'application/json')
  }
  return myHeaders
}

export { fetcher, poster }